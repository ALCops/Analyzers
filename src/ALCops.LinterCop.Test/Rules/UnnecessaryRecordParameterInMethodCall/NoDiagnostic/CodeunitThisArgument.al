table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }

    procedure MyProcedure(MyCodeunitParam: Codeunit MyCodeunit)
    begin
    end;
}

codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        Rec.MyProcedure([|this|]);
        this.MyCodeunitProcedure([|this|]);
    end;

    local procedure MyCodeunitProcedure(MyCodeunitParam: Codeunit MyCodeunit)
    begin
    end;
}
