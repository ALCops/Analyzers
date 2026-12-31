report 50000 MyReport
{
    ProcessingOnly = true;
    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|Rec.FindFirst();|]
        end;
    }
}
/*EOD*/
table 50001 MyOtherTable
{
    Caption = 'My Other Table';
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure DoSomething()
    begin
        [|FindFirst();|]
    end;
}
/*EOD*/
table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}