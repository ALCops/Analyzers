codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
        IsHandled: Boolean;
    begin
        OnBeforeFind(MyRecord, IsHandled);
        if not IsHandled then
            MyRecord.FindSet();
        repeat
            [|MyRecord.CalcFields(MyFlowField)|];
        until MyRecord.Next() = 0;
    end;

    [IntegrationEvent(false, false)]
    local procedure OnBeforeFind(var MyRecord: Record MyTable; var IsHandled: Boolean)
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; Id; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable);
        }
    }

    keys
    {
        key(PK; Id) { Clustered = true; }
    }
}
