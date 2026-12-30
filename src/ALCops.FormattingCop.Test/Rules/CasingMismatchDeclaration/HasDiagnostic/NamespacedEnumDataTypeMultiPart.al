namespace My.Ns;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Enum [|my|].[|ns|].Reason) { }
        field(2; MyOtherField; Enum My.Ns.[|reason|]) { }
    }
}

codeunit 50000 MyCodeunit
{
    var
        WrongNamespace: Enum [|my|].[|ns|].Reason;
        WrongName: Enum My.Ns.[|reason|];
}

enum 50000 Reason
{
    value(0; None) { }
}
