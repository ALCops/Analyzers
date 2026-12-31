codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        OtherTable: Record OtherTable;
    begin
        MyTable.SetAutoCalcFields(MyFlowField);
        while MyTable.Find('>') do begin
            OtherTable.SetAutoCalcFields(MyFlowField);
            OtherTable.FindSet();
            repeat
            until OtherTable.Next() = 0;
        end;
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

table 50101 OtherTable
{
    fields
    {
        field(1; Id; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(OtherTable);
        }
    }

    keys
    {
        key(PK; Id) { Clustered = true; }
    }
}
