report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MySetup)
        {
            column(Description; Description) { }

            trigger OnPreDataItem()
            begin
                [|this.MyDataItem.SetLoadFields(Description)|];
                this.MyDataItem.Get();
                Message(this.MyDataItem.Description);
            end;
        }
    }
}

table 50100 MySetup
{
    fields
    {
        field(1; "Primary Key"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Primary Key") { }
    }
}