codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecords: array[2] of Record MyTable;
    begin
        [|MyRecords[1].SetLoadFields(Description)|];
        MyRecords[1].FindFirst();
        MyRecords[1].Delete();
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
