namespace MyPublisher.MyExtension.MyAppDomain;

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(var [|MyRec: Record MyPublisher.MyExtension.MyAppDomain.MyTable|]): Text
    begin
        exit(MyRec.Name);
    end;
}
