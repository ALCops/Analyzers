codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyPosition: Text)
    var
        MyRecord: Record MyTable;
    begin
        (MyRecord).SetPosition(MyPosition);
        MyRecord.CheckSetup();
        repeat
            [|MyRecord.CalcFields(MyFlowField)|];
        until MyRecord.Next() = 0;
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

    procedure CheckSetup()
    begin
    end;
}
