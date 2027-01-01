xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnPreXmlItem()
                var
                    MyRecord: Record MyTable;
                begin
                    if MyRecord.FindSet() then
                        repeat
                            [|MyRecord.CalcFields(MyFlowField)|];
                        until MyRecord.Next() = 0;
                end;
            }
        }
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
