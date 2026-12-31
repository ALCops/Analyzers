namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable)
    begin
        Message('Start');
        [|MyTable|].FieldError(MyTable."No.");
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}
