page 50100 [|MyApiPage|]
{
    PageType = API;
    APIPublisher = 'MyPublisher';
    APIGroup = 'MyGroup';
    EntityName = 'MyEntityName';
    EntitySetName = 'MyEntitySetName';
    DelayedInsert = true;

    layout
    {
        area(Content)
        {
            group(Group)
            {
                field(id; OtherRec.SystemId) { }
                field(lastModifiedDateTime; OtherRec.SystemModifiedAt) { }
            }
        }
    }

    var
        OtherRec: Record MyOtherTable;
}

table 50101 MyOtherTable { fields { field(1; MyField; Integer) { } } }
