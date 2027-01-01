codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
        MyLine: Record MyLine;
    begin
        [|MyRecord.SetLoadFields(MyRecord.Description)|];
        MyRecord.FindFirst();
        with MyLine do
            Reload(MyRecord);
        MyRecord.Delete();
    end;

    local procedure Reload(var MyRecord: Record MyTable)
    begin
        MyRecord.SetLoadFields();
        MyRecord.FindFirst();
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

table 50101 MyLine
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; MyField; Code[20]) { }
    }
}
