enum 50100 MyEnum
{
    Extensible = true;

    value(0; None) { }
}

enumextension 50100 MyEnumExt extends [|myenum|]
{
    value(50100; Extra) { }
}