xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                UseTemporary = true;

                trigger OnPreXmlItem()
                begin
                    if MyElement.FindSet() then
                        repeat
                            [|MyElement.CalcFields(MyFlowField)|];
                        until MyElement.Next() = 0;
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
