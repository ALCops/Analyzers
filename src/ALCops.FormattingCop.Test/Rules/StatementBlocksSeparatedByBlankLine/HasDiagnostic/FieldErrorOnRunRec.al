codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        Message('Start');
        [|Rec|].FieldError(Rec."No.", 'Invalid value.');
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}
