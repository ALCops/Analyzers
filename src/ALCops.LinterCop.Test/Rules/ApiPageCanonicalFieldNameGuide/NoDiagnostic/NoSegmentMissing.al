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
                field([|normal|]; Rec."Normal No.") { }
                field([|annotation|]; Rec."Annotation No.") { }
                field([|note|]; Rec."Note No.") { }
                field([|VATNO|]; Rec."VAT No.") { }
                field([|number|]; Rec."No.") { }
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Normal No."; Code[20]) { }
        field(2; "Annotation No."; Code[20]) { }
        field(3; "Note No."; Code[20]) { }
        field(4; "VAT No."; Code[20]) { }
        field(5; "No."; Code[20]) { }
    }
}
