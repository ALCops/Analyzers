namespace MyNs;

enum 50000 MyEnum
{
    Extensible = true;

    value(0; None) { }
}

enumextension 50000 MyEnumExt extends [|myns|].MyEnum
{
    value(50000; Extra) { }
}
