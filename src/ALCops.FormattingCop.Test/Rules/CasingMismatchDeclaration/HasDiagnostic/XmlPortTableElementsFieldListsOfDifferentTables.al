table 50100 First
{
    fields
    {
        field(1; Amount; Decimal) { }
        field(2; Total; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(First);
        }
    }

    keys
    {
        key(PK; Amount) { }
    }
}

table 50101 Second
{
    fields
    {
        field(1; amount; Decimal) { }
        field(2; total; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(First);
        }
    }

    keys
    {
        key(PK; amount) { }
    }
}

xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(FirstElement; First)
            {
                CalcFields = [|total|];
                RequestFilterFields = [|amount|];
                SourceTableView = sorting([|amount|]);

                fieldelement(FirstChild; FirstElement.[|amount|]) { }
            }
            tableelement(SecondElement; Second)
            {
                CalcFields = total;
                RequestFilterFields = amount;
                SourceTableView = sorting(amount);

                fieldelement(SecondChild; SecondElement.amount) { }
            }
        }
    }
}
