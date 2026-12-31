codeunit 50100 MyCodeunit
{
    var
        MyRecord: Record MyTable;

    procedure MyProcedure()
    begin
        [|MyRecord.SetLoadFields(MyRecord.Description)|];
        MyRecord.FindFirst();
        MyRecord.Delete();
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
