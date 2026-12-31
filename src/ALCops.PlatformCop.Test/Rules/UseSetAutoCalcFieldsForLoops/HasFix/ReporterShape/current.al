codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        OtherTable: Record OtherTable;
        Total: Integer;
    begin
        if MyTable.FindSet() then
            repeat
                Total += MyTable.Id;
                Total := Total * 2; 

                [|MyTable.CalcFields(MyFlowField)|];
                if MyTable.MyFlowField <> MyTable.Id then begin
                    Total += 1;
                    OtherTable.SetRange(Id, MyTable.Id);
                    if OtherTable.FindSet() then
                        repeat
                            Total += OtherTable.Id;
                        until OtherTable.Next() = 0;
                end;

            until MyTable.Next() = 0;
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
