namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    TableNo = MyPublisher.MyExtension.MyAppDomain.MyTable;

    trigger OnRun()
    begin
        [|Rec.SetLoadFields(Rec.Description)|];
        Rec.FindFirst();
        Rec.Delete();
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
