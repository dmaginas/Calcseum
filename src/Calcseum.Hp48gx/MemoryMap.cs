namespace Calcseum.Hp48gx;

/// <summary>Which device answers at an address: ROM, RAM, hardware registers, or an empty port (hp48gx-hardware.md, section 1).</summary>
internal sealed class MemoryMap
{
    private const int RamSize = 1 << 18;
    private const int LowerRomHalf = 0x7FFFF;
    private const int PageBits = 12;

    private readonly byte[] _rom;
    private readonly byte[] _ram = new byte[RamSize];
    private readonly HardwareRegisters _registers;

    private readonly MemoryController _registerController = new(0x19, 0x19, 0xFFFC0);
    private readonly MemoryController _ramController = new(0x03, 0xF4);
    private readonly MemoryController _bankSwitcherController = new(0x05, 0xF6);
    private readonly MemoryController _port1Controller = new(0x07, 0xF8);
    private readonly MemoryController _port2Controller = new(0x01, 0xF2);

    private readonly MemoryController[] _chain;

    /// <summary>The controllers with windows of whole pages, the highest priority first.</summary>
    private readonly MemoryController[] _priorities;

    /// <summary>The controller that is selected in each page of 1000 nibbles, null for the ROM.</summary>
    private readonly MemoryController?[] _pages = new MemoryController?[0x100000 >> PageBits];

    public MemoryMap(byte[] rom, HardwareRegisters registers)
    {
        _rom = rom;
        _registers = registers;
        _chain = [_registerController, _ramController, _bankSwitcherController, _port1Controller, _port2Controller];
        _priorities = [_ramController, _port1Controller, _bankSwitcherController, _port2Controller];
    }

    /// <summary>The nibbles of the RAM, wherever the program has put it.</summary>
    public Span<byte> Ram => _ram;

    public bool IsRegister(int address) => _registerController.IsSelected(address);

    public int Read(int address)
    {
        if (IsRegister(address))
        {
            return _registers.Read(address & 0x3F);
        }

        var controller = _pages[address >> PageBits];
        if (controller == _ramController)
        {
            return _ram[address & (RamSize - 1)];
        }

        // With DA19 = 1 the pin of port 2 carries the address line of the ROM.
        var isUpperRomVisible = _registers.IsUpperRomVisible;
        if (controller is null || (controller == _port2Controller && isUpperRomVisible))
        {
            return _rom[isUpperRomVisible ? address : address & LowerRomHalf];
        }

        // The bank switcher and the empty ports.
        return 0;
    }

    public void Write(int address, int nibble)
    {
        if (IsRegister(address))
        {
            _registers.Write(address & 0x3F, nibble & 0xF);
        }
        else if (_pages[address >> PageBits] == _ramController)
        {
            _ram[address & (RamSize - 1)] = (byte)(nibble & 0xF);
        }
    }

    public void Configure(int value)
    {
        FindUnconfigured()?.Configure(value);
        SelectPages();
    }

    public void Unconfigure(int address)
    {
        var controller = IsRegister(address) ? _registerController : _pages[address >> PageBits];
        controller?.Unconfigure();
        SelectPages();
    }

    public int Identify() => FindUnconfigured()?.Identity ?? 0;

    /// <summary>The bus command RESET. The registers and the RAM keep their contents.</summary>
    public void Reset()
    {
        foreach (var controller in _chain)
        {
            controller.Unconfigure();
        }

        SelectPages();
    }

    public void Save(BinaryWriter writer)
    {
        foreach (var controller in _chain)
        {
            controller.Save(writer);
        }

        writer.Write(Nibbles.Pack(_ram));
    }

    public void Load(BinaryReader reader)
    {
        foreach (var controller in _chain)
        {
            controller.Load(reader);
        }

        Nibbles.Unpack(reader.ReadBytes(RamSize / 2), _ram);
        SelectPages();
    }

    private MemoryController? FindUnconfigured() => Array.Find(_chain, controller => !controller.IsConfigured);

    private void SelectPages()
    {
        for (var page = 0; page < _pages.Length; page++)
        {
            var address = page << PageBits;
            _pages[page] = Array.Find(_priorities, controller => controller.IsSelected(address));
        }
    }
}
