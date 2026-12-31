report 50100 MyReport
{
    requestpage
    {
    }
}

reportextension 50100 MyReportExtension extends MyReport
{
    requestpage
    {
        trigger OnOpenPage()
        var
            ToRec: Record MyTableA;
            FromRec: Record MyTableB;
        begin
            [|ToRec.TransferFields(FromRec)|];
        end;
    }
}

table 50100 MyTableA
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        [|field(2; MyFieldA; Integer) { }|]
    }
}

table 50101 MyTableB
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        [|field(2; MyFieldB; Integer) { }|]
    }
}
