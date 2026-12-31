table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20])
        {
            trigger OnValidate()
            begin
                Message('Start');
                [|FieldError|]("No.");
            end;
        }
    }

    procedure MyProcedure()
    begin
        Message('Start');
        [|FieldError|]("No.", 'Invalid value.');
    end;
}
