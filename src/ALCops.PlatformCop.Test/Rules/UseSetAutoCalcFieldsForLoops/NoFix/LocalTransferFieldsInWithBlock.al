codeunit 50100 MyCodeunit
{
    procedure MyProcedure(var MyParameter: Record MyTable)
    var
        MyRecord: Record MyTable;
    begin
        with MyRecord do begin
            TransferFields(MyParameter);
            CheckSetup();
            repeat
                [|CalcFields(MyFlowField)|];
            until Next() = 0;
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

    procedure CheckSetup()
    begin
    end;
}
