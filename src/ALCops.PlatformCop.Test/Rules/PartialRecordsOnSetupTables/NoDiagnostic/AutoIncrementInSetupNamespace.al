namespace MyPublisher.MyExtension.Setup;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MySetupLog: Record MySetupLog;
    begin
        [|MySetupLog.SetLoadFields(Description)|];
        MySetupLog.Get(1);
        Message(MySetupLog.Description);
    end;
}

table 50100 MySetupLog
{
    fields
    {
        field(1; "Entry No."; Integer) { AutoIncrement = true; }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Entry No.") { }
    }
}