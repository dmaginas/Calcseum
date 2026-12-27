using Calcseum.Saturn;

namespace Calcseum.Hp48gx;

/// <summary>Keeps the state of the processor. Its time is left out, because only differences of it count.</summary>
internal static class ProcessorState
{
    public static void Save(SaturnProcessor processor, BinaryWriter writer)
    {
        writer.Write(processor.A);
        writer.Write(processor.B);
        writer.Write(processor.C);
        writer.Write(processor.D);
        foreach (var value in processor.R)
        {
            writer.Write(value);
        }

        writer.Write(processor.D0);
        writer.Write(processor.D1);
        writer.Write(processor.PC);
        writer.Write(processor.P);
        writer.Write(processor.ST);
        writer.Write(processor.HST);
        writer.Write(processor.Carry);
        writer.Write(processor.IsDecimal);
        writer.Write(processor.Out);
        foreach (var address in processor.ReturnStack)
        {
            writer.Write(address);
        }

        writer.Write(processor.IsAsleep);
        writer.Write(processor.IsInInterrupt);
        writer.Write(processor.AreKeyInterruptsOn);
        writer.Write((int)processor.KeyInterruptState);
        writer.Write(processor.WasNintActive);
        writer.Write(processor.WasOnActive);
    }

    public static void Load(SaturnProcessor processor, BinaryReader reader)
    {
        processor.A = reader.ReadUInt64();
        processor.B = reader.ReadUInt64();
        processor.C = reader.ReadUInt64();
        processor.D = reader.ReadUInt64();
        for (var i = 0; i < processor.R.Length; i++)
        {
            processor.R[i] = reader.ReadUInt64();
        }

        processor.D0 = reader.ReadInt32();
        processor.D1 = reader.ReadInt32();
        processor.PC = reader.ReadInt32();
        processor.P = reader.ReadInt32();
        processor.ST = reader.ReadInt32();
        processor.HST = reader.ReadInt32();
        processor.Carry = reader.ReadBoolean();
        processor.IsDecimal = reader.ReadBoolean();
        processor.Out = reader.ReadInt32();
        for (var i = 0; i < processor.ReturnStack.Length; i++)
        {
            processor.ReturnStack[i] = reader.ReadInt32();
        }

        processor.IsAsleep = reader.ReadBoolean();
        processor.IsInInterrupt = reader.ReadBoolean();
        processor.AreKeyInterruptsOn = reader.ReadBoolean();
        processor.KeyInterruptState = (KeyInterruptState)reader.ReadInt32();
        processor.WasNintActive = reader.ReadBoolean();
        processor.WasOnActive = reader.ReadBoolean();
    }
}
