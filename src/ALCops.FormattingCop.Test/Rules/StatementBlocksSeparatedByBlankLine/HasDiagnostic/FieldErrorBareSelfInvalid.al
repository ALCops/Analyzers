table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        Message('Start');
        [|FieldError|](UndefinedField, 'Invalid value.');
    end;
}
