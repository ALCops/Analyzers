namespace My.Ns;

codeunit 50000 MyCodeunit
{
    var
        MyReason: Enum [|My|].[|Ns|].[|Reason|];
}

enum 50000 Reason
{
    value(0; None) { }
}
