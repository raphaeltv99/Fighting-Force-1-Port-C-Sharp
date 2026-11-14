// Usings globais do FF1.Game: deixam o código traduzido parecido com o C do Ghidra.
// Copie para: src/FF1.Game/GlobalUsings.cs
global using FF1.Runtime;
global using FF1.Psx;
global using static FF1.Runtime.Mem;      // U8, S16, W32, ...
global using static FF1.Runtime.Ghidra;   // CONCAT22, trap, setCopReg, ...
global using static FF1.Psx.PsyQ;         // memset, rand, DrawOTag, ...

// Apelidos dos tipos do Ghidra (assim "undefined4 uVar1;" compila igual ao C).
global using undefined = System.Byte;
global using undefined1 = System.Byte;
global using undefined2 = System.UInt16;
global using undefined4 = System.UInt32;
global using undefined8 = System.UInt64;
global using uchar = System.Byte;
global using longlong = System.Int64;
global using ulonglong = System.UInt64;
