namespace MyNs;

codeunit 50000 MyCodeunit
{
    var
        MyReason: Enum MyNs.Reason;
}

enum 50000 Reason
{
    value(0; None) { }
}
