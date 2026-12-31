table 50100 First
{
    fields
    {
        field(1; Amount; Decimal) { }
    }
}

table 50101 Second
{
    fields
    {
        field(1; amount; Decimal) { }
    }
}

report 50100 MyReport
{
    dataset
    {
        dataitem(FirstItem; First) { }
        dataitem(SecondItem; Second) { }
    }
}

reportextension 50100 MyReportExtension extends MyReport
{
    dataset
    {
        add(FirstItem)
        {
            column(FirstTotal; [|Amount|] * 2) { }
        }
        add(SecondItem)
        {
            column(SecondTotal; Amount * 2) { }
        }
        modify(FirstItem)
        {
            RequestFilterFields = [|Amount|];
        }
        modify(SecondItem)
        {
            RequestFilterFields = Amount;
        }
    }
}
