namespace MyPublisher.MyExtension.MyAppDomain;

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure [|Compute|](Input: Integer): Integer
    var
        MyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        if Input = 1 then
            exit(10);

        MyTable.FieldError(MyTable."No.");
    end;
}
