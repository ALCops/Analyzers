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
        dataitem(FirstItem; First)
        {
            column(FirstTotal; [|Amount|] * 2) { }

            dataitem(SecondItem; Second)
            {
                column(SecondTotal; Amount * 2) { }
            }
        }
    }
}
