namespace Calcseum.Hp48gx;

/// <summary>
/// One of the controllers that a program can move (hp48gx-hardware.md, 1.4 and 1.5). It takes a size and then an address,
/// or only an address if its size is fixed.
/// </summary>
/// <param name="sizeIdentity">The low byte of C=ID while the controller waits for its size.</param>
/// <param name="addressIdentity">The low byte of C=ID while the controller waits for its address.</param>
/// <param name="fixedMask">The mask of a controller with a fixed size, otherwise null.</param>
internal sealed class MemoryController(int sizeIdentity, int addressIdentity, int? fixedMask = null)
{
    /// <summary>The bits of the size and of the address that count.</summary>
    private const int ValueMask = 0xFF000;

    // The last values stay after UNCNFG, because C=ID shows them.
    private int _mask = fixedMask ?? 0;
    private int _base;
    private bool _hasSize = fixedMask is not null;

    public bool IsConfigured { get; private set; }

    public int Identity => _hasSize ? _base | addressIdentity : _mask | sizeIdentity;

    /// <summary>Takes the value of CONFIG.</summary>
    public void Configure(int value)
    {
        if (!_hasSize)
        {
            _mask = value & ValueMask;
            _hasSize = true;
            return;
        }

        _base = value & _mask;
        IsConfigured = true;
    }

    public void Unconfigure()
    {
        IsConfigured = false;
        _hasSize = fixedMask is not null;
    }

    public void Save(BinaryWriter writer)
    {
        writer.Write(_mask);
        writer.Write(_base);
        writer.Write(_hasSize);
        writer.Write(IsConfigured);
    }

    public void Load(BinaryReader reader)
    {
        _mask = reader.ReadInt32();
        _base = reader.ReadInt32();
        _hasSize = reader.ReadBoolean();
        IsConfigured = reader.ReadBoolean();
    }

    public bool IsSelected(int address) => IsConfigured && (address & _mask) == _base;
}
