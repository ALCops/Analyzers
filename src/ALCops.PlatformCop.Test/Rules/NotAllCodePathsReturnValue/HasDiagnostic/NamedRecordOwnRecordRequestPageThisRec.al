table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        procedure [|Build|]() Result: Record MyTable
        begin
            this.Rec."No." := 'A';
        end;
    }
}
