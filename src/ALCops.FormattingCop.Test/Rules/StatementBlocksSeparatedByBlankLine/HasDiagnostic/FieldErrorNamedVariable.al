codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        Message('Start');
        [|MyTable|].FieldError(MyTable."No.");
    end;

    procedure MyProcedureWithText(var MyTable: Record MyTable temporary)
    begin
        Message('Start');
        [|MyTable|].FieldError(MyTable."No.", 'Invalid value.');
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}
