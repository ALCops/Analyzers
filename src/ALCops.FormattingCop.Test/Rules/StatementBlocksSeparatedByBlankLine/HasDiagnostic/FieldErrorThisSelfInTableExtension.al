table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}

tableextension 50101 MyTableExtension extends MyTable
{
    fields
    {
        field(50101; "My Field"; Integer)
        {
            trigger OnValidate()
            begin
                Message('Start');
                [|this|].FieldError("No.");
            end;
        }
    }

    procedure MyProcedure()
    begin
        Message('Start');
        [|this|].FieldError("No.", 'Invalid value.');
    end;
}
