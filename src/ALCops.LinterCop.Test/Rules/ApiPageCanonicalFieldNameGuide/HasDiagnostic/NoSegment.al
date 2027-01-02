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
                field([|itemNo|]; Rec."Item No.") { }
                field([|customerNO|]; Rec."Customer No.") { }
                field([|noteNo|]; Rec."Note No.") { }
                field([|documentno|]; Rec."Document No.") { }
                field([|customerVATNo|]; Rec."Customer VAT No.") { }
                field([|vendorItemNo2|]; Rec."Vendor Item No. 2") { }
                field([|noOfNotes|]; Rec."No. of Notes") { }
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Item No."; Code[20]) { }
        field(2; "Customer No."; Code[20]) { }
        field(3; "Note No."; Code[20]) { }
        field(4; "Document No."; Code[20]) { }
        field(5; "Customer VAT No."; Code[20]) { }
        field(6; "Vendor Item No. 2"; Code[20]) { }
        field(7; "No. of Notes"; Code[20]) { }
    }
}
