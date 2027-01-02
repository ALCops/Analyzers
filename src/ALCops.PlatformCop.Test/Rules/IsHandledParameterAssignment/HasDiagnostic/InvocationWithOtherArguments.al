codeunit 50100 MyCodeunit
{
    trigger OnRun()
    var
        IsHandled: Boolean;
    begin
        OnCodeunitRun(IsHandled);
    end;

    [IntegrationEvent(false, false)]
    local procedure OnCodeunitRun(var IsHandled: Boolean)
    begin
    end;
}

codeunit 50101 MySubscriber
{
    [EventSubscriber(ObjectType::Codeunit, Codeunit::MyCodeunit, OnCodeunitRun, '', false, false)]
    local procedure OnCodeunitRun_MyCodeunit(var IsHandled: Boolean)
    var
        MyTable: Record MyTable;
    begin
        MyVarProcedure(1, [|IsHandled|]);
        MyRecordProcedure(MyTable, [|IsHandled|]);
    end;

    local procedure MyProcedure(): Boolean;
    begin
    end;

    local procedure MyVarProcedure(Value: Integer; var Param: Boolean)
    begin
        Param := false;
    end;

    local procedure MyRecordProcedure(var MyTable: Record MyTable; var Param: Boolean)
    begin
        Param := false;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}