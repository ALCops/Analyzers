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

report 50100 MyReport
{
    dataset
    {
        dataitem(FirstItem; First)
        {
            CalcFields = [|total|];
            DataItemTableView = sorting([|amount|]);
            RequestFilterFields = [|amount|];
        }
        dataitem(SecondItem; Second)
        {
            CalcFields = total;
            DataItemTableView = sorting(amount);
            RequestFilterFields = amount;
        }
    }
}
