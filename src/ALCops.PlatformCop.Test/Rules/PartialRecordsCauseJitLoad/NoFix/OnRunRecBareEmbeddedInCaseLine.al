codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    var
        MyFlag: Boolean;

    trigger OnRun()
    begin
        case MyFlag of
            true:
                [|SetLoadFields(Description)|];
            else
                SetLoadFields("No.");
        end;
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
