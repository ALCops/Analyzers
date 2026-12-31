namespace MyPublisher.MyExtension.MyAppDomain;

page 50100 MyApiPage
{
    PageType = API;
    APIPublisher = 'MyPublisher';
    APIGroup = 'MyGroup';
    EntityName = 'MyEntityName';
    EntitySetName = 'MyEntitySetName';
    SourceTable = MyPublisher.MyExtension.MyAppDomain.MyTable;
    DelayedInsert = true;

    layout
    {
        area(Content)
        {
            repeater(Group)
            {
                field([|no|]; OtherRec."No.") { }
            }
        }
    }

    var
        OtherRec: Record MyPublisher.MyExtension.MyAppDomain.MyOtherTable;
}

table 50100 MyTable { fields { field(1; "No."; Code[20]) { } } }
table 50101 MyOtherTable { fields { field(1; "No."; Code[20]) { } } }
