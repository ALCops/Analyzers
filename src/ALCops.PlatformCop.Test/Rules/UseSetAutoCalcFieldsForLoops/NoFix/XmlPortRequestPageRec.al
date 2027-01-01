xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
        }
    }

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            if Rec.FindSet() then
                repeat
                    [|Rec.CalcFields(MyFlowField)|];
                until Rec.Next() = 0;
        end;
    }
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
