using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace DotNetMastery.Chapter07;

public static class IlReader
{
    public static string[] OpCodes(MethodInfo method)
    {
        ArgumentNullException.ThrowIfNull(method);
        if (method.Module.Assembly.IsDynamic || string.IsNullOrEmpty(method.Module.Assembly.Location))
        {
            throw new InvalidOperationException("IL is only available for an assembly loaded from disk.");
        }

        using FileStream stream = File.OpenRead(method.Module.Assembly.Location);
        using var pe = new PEReader(stream);
        MetadataReader reader = pe.GetMetadataReader();
        var handle = (MethodDefinitionHandle)MetadataTokens.EntityHandle(method.MetadataToken);
        MethodDefinition definition = reader.GetMethodDefinition(handle);
        if (definition.RelativeVirtualAddress == 0)
        {
            throw new InvalidOperationException("Method has no IL body.");
        }

        MethodBodyBlock body = pe.GetMethodBody(definition.RelativeVirtualAddress);
        return Decode(body.GetILContent()).ToArray();
    }

    private static List<string> Decode(ImmutableArray<byte> bytes)
    {
        var names = new List<string>();
        int index = 0;
        while (index < bytes.Length)
        {
            int code = bytes[index++];
            if (code == 0xFE)
            {
                code = 0xFE00 | bytes[index++];
            }

            var op = (ILOpCode)code;
            names.Add(op.ToString());
            int size = OperandSize(op);
            if (size < 0)
            {
                int count = ReadInt32(bytes, index);
                index += 4 + (count * 4);
            }
            else
            {
                index += size;
            }
        }

        return names;
    }

    private static int ReadInt32(ImmutableArray<byte> bytes, int index) =>
        bytes[index]
        | (bytes[index + 1] << 8)
        | (bytes[index + 2] << 16)
        | (bytes[index + 3] << 24);

    // Sizes follow the ECMA-335 opcode table. Switch is variable.
    private static int OperandSize(ILOpCode op) => op switch
    {
        ILOpCode.Ldarg_s or ILOpCode.Ldarga_s or ILOpCode.Starg_s
            or ILOpCode.Ldloc_s or ILOpCode.Ldloca_s or ILOpCode.Stloc_s
            or ILOpCode.Ldc_i4_s
            or ILOpCode.Br_s or ILOpCode.Brfalse_s or ILOpCode.Brtrue_s
            or ILOpCode.Beq_s or ILOpCode.Bge_s or ILOpCode.Bgt_s
            or ILOpCode.Ble_s or ILOpCode.Blt_s or ILOpCode.Bne_un_s
            or ILOpCode.Bge_un_s or ILOpCode.Bgt_un_s or ILOpCode.Ble_un_s or ILOpCode.Blt_un_s
            or ILOpCode.Leave_s or ILOpCode.Unaligned => 1,
        ILOpCode.Ldarg or ILOpCode.Ldarga or ILOpCode.Starg
            or ILOpCode.Ldloc or ILOpCode.Ldloca or ILOpCode.Stloc => 2,
        ILOpCode.Ldc_i4 or ILOpCode.Ldc_r4
            or ILOpCode.Br or ILOpCode.Brfalse or ILOpCode.Brtrue
            or ILOpCode.Beq or ILOpCode.Bge or ILOpCode.Bgt
            or ILOpCode.Ble or ILOpCode.Blt or ILOpCode.Bne_un
            or ILOpCode.Bge_un or ILOpCode.Bgt_un or ILOpCode.Ble_un or ILOpCode.Blt_un
            or ILOpCode.Leave
            or ILOpCode.Call or ILOpCode.Callvirt or ILOpCode.Calli or ILOpCode.Newobj
            or ILOpCode.Ldstr or ILOpCode.Ldtoken
            or ILOpCode.Ldfld or ILOpCode.Ldflda or ILOpCode.Stfld
            or ILOpCode.Ldsfld or ILOpCode.Ldsflda or ILOpCode.Stsfld
            or ILOpCode.Box or ILOpCode.Unbox or ILOpCode.Unbox_any or ILOpCode.Newarr
            or ILOpCode.Castclass or ILOpCode.Isinst
            or ILOpCode.Ldftn or ILOpCode.Ldvirtftn
            or ILOpCode.Initobj or ILOpCode.Constrained or ILOpCode.Sizeof
            or ILOpCode.Ldelema or ILOpCode.Ldelem or ILOpCode.Stelem
            or ILOpCode.Refanyval => 4,
        ILOpCode.Ldc_i8 or ILOpCode.Ldc_r8 => 8,
        ILOpCode.Switch => -1,
        _ => 0,
    };
}
