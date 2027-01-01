codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        /* The next statement
           only needs one field */ [|MyTable.SetLoadFields(MyTable."No.")|]; // one field
        MyTable.Get('001');
        MyTable.Description := 'Updated';
        MyTable.Delete();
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
