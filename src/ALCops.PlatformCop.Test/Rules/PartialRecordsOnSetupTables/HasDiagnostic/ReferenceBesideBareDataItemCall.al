report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyMaster)
        {
            trigger OnPreDataItem()
            var
                MyReference: Record MyReference;
            begin
                SetRange("No.");
                [|MyReference.SetLoadFields(Description)|];
                MyReference.Get('A');
                Message(MyReference.Description);
            end;

            trigger OnAfterGetRecord()
            var
                OtherReference: Record MyReference;
            begin
                [|OtherReference.SetLoadFields(Description)|];
                OtherReference.Get("No.");
                Message(OtherReference.Description);
            end;
        }
    }
}

table 50101 MyMaster
{
    fields
    {
        field(1; "No."; Code[10]) { }
    }
}

table 50100 MyReference
{
    fields
    {
        field(1; "Code"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Code") { }
    }
}