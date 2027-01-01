codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        [|SetLoadFields(Description)|];
        FindFirst();
        SetReload := true;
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

    procedure Reload()
    begin
        SetLoadFields();
        FindFirst();
    end;

    procedure SetReload(Value: Boolean)
    begin
        Reload();
    end;
}
