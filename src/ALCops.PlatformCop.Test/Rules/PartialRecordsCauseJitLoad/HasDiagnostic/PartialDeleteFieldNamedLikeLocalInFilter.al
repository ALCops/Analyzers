codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        [|MyRecord.SetLoadFields(MyRecord.Description)|];
        MyRecord.FindFirst();
        MyRecord.SetRange(MyRecord);
        MyRecord.Delete();
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Description; Text[100]) { }
        field(3; MyRecord; Code[20]) { }
    }

    keys
    {
        key(PK; "No.") { Clustered = true; }
    }
}
