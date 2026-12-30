namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Enum [|myns|].Reason) { }
        field(2; MyOtherField; Enum MyNs.[|reason|]) { }
    }
}

codeunit 50000 MyCodeunit
{
    var
        WrongNamespace: Enum [|myns|].Reason;
        WrongName: Enum MyNs.[|reason|];
}

enum 50000 Reason
{
    value(0; None) { }
}
