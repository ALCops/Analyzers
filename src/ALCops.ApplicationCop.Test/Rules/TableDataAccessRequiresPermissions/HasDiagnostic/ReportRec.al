report 50000 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;
    }

    trigger OnPreReport()
    begin
        [|Rec.FindFirst();|]
        [|Rec.Insert();|]
        [|Rec.Modify();|]
        [|Rec.Delete();|]
    end;

    procedure DoSomething()
    begin
        [|Rec.FindFirst();|]
        [|Rec.Insert();|]
        [|Rec.Modify();|]
        [|Rec.Delete();|]
    end;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
