reportextension 50101 MyReportExt extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnBeforePreDataItem()
            begin
                [|MyDataItem.SetLoadFields(Description)|];
                MyDataItem.Get();
                Message(MyDataItem.Description);
            end;
        }
    }
}

report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MySetup) { }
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