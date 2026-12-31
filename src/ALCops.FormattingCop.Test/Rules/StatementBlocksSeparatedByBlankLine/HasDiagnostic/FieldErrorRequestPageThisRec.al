report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            Message('Start');
            [|this|].Rec.FieldError(this.Rec."No.");
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}
