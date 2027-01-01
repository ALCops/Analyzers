codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        [|SetLoadFields(Description)|];
        [|AddLoadFields("No.")|];
        [|Rec.AddLoadFields(Rec.Description)|];
        FindFirst();
        Delete();
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }

    keys
    {
        key(PK; "No.") { Clustered = true; }
    }
}
