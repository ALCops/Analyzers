table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(var [|MyRec: Record MyTable|])
    begin
        this.TakeRecord(MyRec);
    end;

    procedure TakeRecord(var OtherRec: Record MyTable)
    begin
        OtherRec.Modify();
    end;
}
