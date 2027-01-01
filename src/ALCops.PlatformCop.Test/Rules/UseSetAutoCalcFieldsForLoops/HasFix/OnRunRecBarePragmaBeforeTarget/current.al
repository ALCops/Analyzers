codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
#pragma warning disable AL0432
        Reset();
#pragma warning restore AL0432
        SetRange(Id, 1);
        if FindSet() then
            repeat
                [|CalcFields(MyFlowField)|];
            until Next() = 0;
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
