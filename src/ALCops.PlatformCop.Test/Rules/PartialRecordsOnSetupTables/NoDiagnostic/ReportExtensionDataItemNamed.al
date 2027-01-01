reportextension 50101 MyReportExt extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MySetup)
            {
                trigger OnPreDataItem()
                begin
                    [|MyAddedDataItem.SetLoadFields(Description)|];
                    MyAddedDataItem.Get();
                    Message(MyAddedDataItem.Description);
                end;
            }
        }
    }
}

report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MySetup)
        {
            column(Description; Description) { }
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