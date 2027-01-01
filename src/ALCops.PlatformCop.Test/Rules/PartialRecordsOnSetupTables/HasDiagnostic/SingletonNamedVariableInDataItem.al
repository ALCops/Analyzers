report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MySetup)
        {
            column(Description; Description) { }

            trigger OnPreDataItem()
            begin
                [|MySetup.SetLoadFields(Description)|];
                MySetup.Get();
                Message(MySetup.Description);
            end;
        }
    }

    var
        MySetup: Record MySetup;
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