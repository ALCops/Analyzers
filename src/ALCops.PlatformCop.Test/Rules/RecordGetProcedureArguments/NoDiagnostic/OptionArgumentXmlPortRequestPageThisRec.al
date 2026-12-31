xmlport 50100 MyXmlport
{
    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|this.Rec.Get(this.Rec."Object Type"::Report, this.Rec."Object ID")|];
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Object Type"; Option) { OptionMembers = Table,Report; }
        field(2; "Object ID"; Integer) { }
        field(3; "Other Type"; Option) { OptionMembers = Table,Report; }
    }

    keys
    {
        key(PK; "Object Type", "Object ID") { }
    }
}
