page 50100 MyApiPage
{
    PageType = API;
    APIPublisher = 'MyPublisher';
    APIGroup = 'MyGroup';
    EntityName = 'MyEntityName';
    EntitySetName = 'MyEntitySetName';
    SourceTable = MyTable;
    DelayedInsert = true;

    layout
    {
        area(Content)
        {
            repeater(Group)
            {
                field([|name|]; Rec.name) { }
                field([|no|]; Rec."no.") { }
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "no."; Code[20]) { }
        field(2; name; Text[100]) { }
    }
}
