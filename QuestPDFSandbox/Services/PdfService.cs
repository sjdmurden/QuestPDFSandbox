using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Companion;

namespace QuestPDFSandbox.Services
{
    public class PdfService
    {
        public byte[] GeneratePdf()
        {
            var policyDocument = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    /*page.Header()
                        .AlignCenter()
                        .Text("Certificate of Motor Insurance")
                        .FontFamily("Times New Roman")
                        .FontSize(30).Bold();*/

                    page.Header().Padding(5).Column(headerCol =>
                    {
                        headerCol.Item().Row(row =>
                        {
                            var pretiumLogo = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "pretium_nobackground.png");
                            var logoBytes = File.ReadAllBytes(pretiumLogo);

                            row.RelativeItem().AlignLeft().Column(column =>
                            {
                                column.Item().PaddingBottom(10).Text("Certificate of Motor Insurance")
                                    .FontFamily("Times New Roman")
                                    .FontSize(25);

                            });

                            row.RelativeItem().AlignRight().Column(column =>
                            {
                                column.Item().PaddingBottom(10).Text("Pretium Agency")
                                    .FontSize(12)
                                    .Bold()
                                    .FontColor(QuestPDF.Helpers.Colors.Blue.Medium);

                                column.Item()
                                    .Height(40)
                                    .AlignRight()
                                    .Image(Image.FromBinaryData(logoBytes))
                                    .FitArea();
                            });
                        });


                        headerCol.Item().PaddingTop(10).LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Lighten2);
                    });

                    // put horizontal line here -------------------------

                    // ------------------- PAGE 1 --------------------------------
                    page.Content().Column(column =>
                    {
                        const int nestingSize = 25;
                        column.Spacing(10);

                        column.Item()
                            .Text($"POLICY NUMBER: [policyNumber]")
                            .FontSize(11)
                            .FontColor(Colors.Blue.Darken2);

                        column.Item()
                            .Text($"QUOTE NUMBER: [quoteId]")
                            .FontSize(11)
                            .FontColor(Colors.Blue.Darken2);

                        // Bordered section
                        column.Item()
                            .Border(2)
                            .BorderColor(Colors.Red.Medium)
                            .Padding(10)
                            .Column(innerColumn =>
                            {
                                AddListItem(innerColumn, 0, "1.", "Description of vehicle(s)", isBold: true);
                                AddListItem(innerColumn, 1, "-", "Any motor vehicle...");

                                AddListItem(innerColumn, 0, "2.", "Name of policyholder", isBold: true);
                                AddListItem(innerColumn, 1, "-", $"[clientName]");

                                // 3
                                AddListItem(innerColumn, 0, "3.", "Effective date and time of the commencement of insurance for the purpose of the relevant law", isBold: true);
                                AddListItem(innerColumn, 1, "-", $"[clientStartDate]");

                                // 4
                                AddListItem(innerColumn, 0, "4.", "Date of expiry of insurance", isBold: true);
                                AddListItem(innerColumn, 1, "-", $"[clientEndDate]");

                                // 5
                                AddListItem(innerColumn, 0, "5.", "Persons or classes of persons entitled to drive", isBold: true);
                                AddListItem(innerColumn, 1, "-", "Any person who is driving on the order or with the permission of the policyholder.");
                                AddListItem(innerColumn, 1, "-", "Providing that the person driving has a licence to drive the vehicle or has held and is not disqualified from or prohibited by law from holding or obtaining such a licence");

                                // 6
                                AddListItem(innerColumn, 0, "6.", "Limitations as to use", isBold: true);
                                AddListItem(innerColumn, 1, "-", "Use for social, domestic and pleasure purposes");
                                AddListItem(innerColumn, 1, "-", "Use in connection with the policyholder's business.");
                                AddListItem(innerColumn, 1, "-", "Use in connection with the business of any hirer including the carriage of goods for hire and reward.");

                                AddListItem(innerColumn, 0, "", "Unless specified under section 6 of this certificate of insurance, this policy does not cover:");
                                AddListItem(innerColumn, 0, "", "Use for hiring, the letting on hire, the carriage of passengers and goods for hire or reward, racing, pacemaking, use in any contest, reliability or speed trial or the use for any purpose in connection with the motor trade.");
                                AddListItem(innerColumn, 0, "", "I hereby certify that the policy to which this certificate of insurance relates satisfies the requirements of the relevant law applicable in Great Britain, Northern Ireland, Isle of Man and the Islands of Guernsey, Jersey and Alderney.");
                                AddListItem(innerColumn, 0, "", "For and on behalf of the Underwriter subscribing ERS, 30 Fenchurch Street, London EC3M 3BD");
                                AddListItem(innerColumn, 0, "", "Authorised Insurer");
                                AddListItem(innerColumn, 0, "", "");
                                AddListItem(innerColumn, 0, "", "--- signature here ---");
                                AddListItem(innerColumn, 0, "", "");
                                AddListItem(innerColumn, 0, "", "Active Underwriter");
                                AddListItem(innerColumn, 0, "", "");
                                AddListItem(innerColumn, 0, "", "Advice to third parties - Nothing contained in this certificate of insurance affects your rights as a third party to\r\nmake a claim.");
                            });


                        // Helper function
                        void AddListItem(ColumnDescriptor col, int nestingLevel, string bulletText, string text, bool isBold = false)
                        {
                            col.Item().Row(row =>
                            {
                                row.ConstantItem(nestingSize * nestingLevel);

                                // Bullet styling
                                var bullet = row.ConstantItem(nestingSize).Text(bulletText).FontSize(11);
                                if (isBold) bullet.Bold();

                                // Main text styling
                                var textItem = row.RelativeItem().Text(text).FontSize(11);
                                if (isBold) textItem.Bold();
                            });
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.CurrentPageNumber();
                            text.Span(" / ");
                            text.TotalPages();
                        });
                });


                // ------------------- PAGE 2 --------------------------------
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    // ----------------- HEADER -------------------
                    page.Header().Padding(5).Column(headerCol =>
                    {
                        headerCol.Item().Row(row =>
                        {
                            row.RelativeItem().AlignLeft().Column(column =>
                            {
                                column.Item().PaddingBottom(10).Text("Renewal")
                                    .FontSize(16).Bold();
                                column.Item().Text($"[clientName]")
                                    .FontSize(16).Bold();
                                column.Item().PaddingBottom(10).Text($"Policy Number: [policyNumber]")
                                    .FontSize(12).Bold();
                                column.Item().PaddingBottom(10).Text($"Broker Agency Number: --broker num--")
                                    .FontSize(12).Bold();
                                column.Item().PaddingBottom(10).Text($"Scheme: -- scheme num here --")
                                    .FontSize(12).Bold();
                                column.Item().Text($"[currentDate]")
                                    .FontSize(12).Bold();
                            });

                            row.RelativeItem().AlignRight().Column(column =>
                            {
                                column.Item().PaddingBottom(10).Text("Pretium Agency")
                                    .FontSize(12).Bold()
                                    .FontColor(QuestPDF.Helpers.Colors.Blue.Medium);
                            });
                        });

                        headerCol.Item().PaddingTop(10)
                            .LineHorizontal(1)
                            .LineColor(QuestPDF.Helpers.Colors.Grey.Lighten2);
                    });
                    // ------------- HEADER END ------------------------------


                    page.Content().PaddingTop(10).Column(column =>
                    {
                        // ---------- FIRST TABLE (Policy Details) ----------
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(30);
                                columns.RelativeColumn(70);
                            });

                            table.Header(header =>
                            {
                                header.Cell().BorderBottom(2).Padding(8).Text("Policy").Bold();
                                header.Cell().BorderBottom(2).Padding(8).Text("").Bold();
                            });

                            table.Cell().Padding(8).Text("Policyholder").Bold();
                            table.Cell().Padding(8).Text($"[clientName]");

                            table.Cell().Padding(8).Text("Address").Bold();
                            table.Cell().Padding(8).Text("address here");

                            table.Cell().Padding(8).Text("Commencement date and time").Bold();
                            table.Cell().Padding(8).Text("start date here");

                            table.Cell().Padding(8).Text("Expiry Date").Bold();
                            table.Cell().Padding(8).Text("end date here");

                            table.Cell().Padding(8).Text("Reason for issue").Bold();
                            table.Cell().Padding(8).Text("reason here");

                            table.Cell().Padding(8).Text("Declaration Frequency").Bold();
                            table.Cell().Padding(8).Text("declaration here");
                        });

                        // some spacing between tables
                        column.Item().PaddingTop(25);





                        // ---------- SECOND TABLE (Premium Details) ----------
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(50);
                                columns.RelativeColumn(50);
                            });

                            table.Header(header =>
                            {
                                header.Cell().BorderBottom(2).Padding(8).Text("Premium").Bold();
                                header.Cell().BorderBottom(2).Padding(8).Text("").Bold();
                            });

                            table.Cell().Padding(8).Text("Premium (excluding IPT)").Bold();
                            table.Cell().Padding(8).Text("gross premium here");

                            table.Cell().Padding(8).Text("IPT").Bold();
                            table.Cell().Padding(8).Text("IPT here");

                            table.Cell().Padding(8).Text("Total Premium Due").Bold();
                            table.Cell().Padding(8).Text("gross premium plus IPT here");
                        });

                        // some spacing between tables
                        column.Item().PaddingTop(25);

                        // ------------------- VEHICLE DETAILS TABLE -------------------                        

                        column.Item().PaddingBottom(10).Text("Vehicle Details").Bold();

                        column.Item().DefaultTextStyle(x => x.FontSize(7)).Table(table =>
                        {

                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });


                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderStyle).Text("Vehicle Type");
                                header.Cell().Element(HeaderStyle).Text("Vehicle Numbers");
                                header.Cell().Element(HeaderStyle).Text("Registration Number");
                                header.Cell().Element(HeaderStyle).Text("CC");
                                header.Cell().Element(HeaderStyle).Text("GVW");
                                header.Cell().Element(HeaderStyle).Text("No. of Seats");
                                header.Cell().Element(HeaderStyle).Text("Cover");
                                header.Cell().Element(HeaderStyle).Text("Class of Use");
                                header.Cell().Element(HeaderStyle).Text("Annual Rate Per Vehicle (excl. IPT)");
                            });

                            static IContainer HeaderStyle(IContainer container)
                                => container
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Grey.Medium)
                                    .Background(Colors.Grey.Lighten3)
                                    .PaddingVertical(6)
                                    .PaddingHorizontal(4)
                                    .AlignMiddle()
                                    .DefaultTextStyle(x => x
                                        .FontSize(8)
                                        .SemiBold()
                                    );
                            static IContainer CellStyle(IContainer container)
                                => container
                                    .BorderBottom(0.5f)
                                    .BorderColor(Colors.Grey.Lighten1)
                                    .PaddingVertical(5)
                                    .PaddingHorizontal(4)
                                    .AlignMiddle()
                                    .DefaultTextStyle(x => x
                                        .FontSize(8)
                                    );

                            // cars row
                            table.Cell().Element(CellStyle).Text("Cars");
                            table.Cell().Element(CellStyle).Text("<<Car nums>>");
                            table.Cell().Element(CellStyle).Text("<<All>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<gvw>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text($"[coverType]");
                            table.Cell().Element(CellStyle).Text($"[class of use]");
                            table.Cell().Element(CellStyle).Text($"[car Expo rating]");

                            // vans row
                            table.Cell().Element(CellStyle).Text("Vans");
                            table.Cell().Element(CellStyle).Text("<<Van nums>>");
                            table.Cell().Element(CellStyle).Text("<<All>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<gvw>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text($"[coverType]");
                            table.Cell().Element(CellStyle).Text($"[class of use]");
                            table.Cell().Element(CellStyle).Text($"[vans Expo rating]");

                            // minibuses row
                            table.Cell().Element(CellStyle).Text("Minibuses");
                            table.Cell().Element(CellStyle).Text("<<Minibus nums>>");
                            table.Cell().Element(CellStyle).Text("<<All>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<gvw>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text($"[coverType]");
                            table.Cell().Element(CellStyle).Text($"[class of use]");
                            table.Cell().Element(CellStyle).Text($"[Minibus Expo rating]");

                            // hgv row
                            table.Cell().Element(CellStyle).Text("HGVs");
                            table.Cell().Element(CellStyle).Text("<<HGV nums>>");
                            table.Cell().Element(CellStyle).Text("<<All>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<gvw>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text($"[coverType]");
                            table.Cell().Element(CellStyle).Text($"[class of use]");
                            table.Cell().Element(CellStyle).Text($"[HGV Expo rating]");


                        });

                        // ------------------- PERMITTED DRIVERS TABLE -------------------                        

                        column.Item().PaddingBottom(10).Text("Permitted Drivers").Bold();

                        column.Item().DefaultTextStyle(x => x.FontSize(7)).Table(table =>
                        {

                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderStyle).Text("Vehicle Type");
                                header.Cell().Element(HeaderStyle).Text("Registration Number");
                                header.Cell().Element(HeaderStyle).Text("CC");
                                header.Cell().Element(HeaderStyle).Text("GVW");
                                header.Cell().Element(HeaderStyle).Text("No. of Seats");
                                header.Cell().Element(HeaderStyle).Text("Driver Restrictions");
                            });

                            static IContainer HeaderStyle(IContainer container)
                                => container
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Grey.Medium)
                                    .Background(Colors.Grey.Lighten3)
                                    .PaddingVertical(6)
                                    .PaddingHorizontal(4)
                                    .AlignMiddle()
                                    .DefaultTextStyle(x => x
                                        .FontSize(8)
                                        .SemiBold()
                                    );
                            static IContainer CellStyle(IContainer container)
                                => container
                                    .BorderBottom(0.5f)
                                    .BorderColor(Colors.Grey.Lighten1)
                                    .PaddingVertical(5)
                                    .PaddingHorizontal(4)
                                    .AlignMiddle()
                                    .DefaultTextStyle(x => x
                                        .FontSize(8)
                                    );

                            // cars row
                            table.Cell().Element(CellStyle).Text("Cars");
                            table.Cell().Element(CellStyle).Text("ALL");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<GVW>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("Any Driver - Excluding Drivers Under 21");

                            // vans row
                            table.Cell().Element(CellStyle).Text("Vans");
                            table.Cell().Element(CellStyle).Text("ALL");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<GVW>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("Any Driver - Excluding Drivers Under 21");

                            // minibus row
                            table.Cell().Element(CellStyle).Text("Minibuses");
                            table.Cell().Element(CellStyle).Text("ALL");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<GVW>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("Any Driver - Excluding Drivers Under 21");

                            // HGV row
                            table.Cell().Element(CellStyle).Text("HGVs");
                            table.Cell().Element(CellStyle).Text("ALL");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<GVW>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("Any Driver - Excluding Drivers Under 21");

                        });

                        // ------------------ VEHICLE EXCESS DETAILS TABLE ---------------------
                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Vehicle Excess Detail").Bold();

                        column.Item().PaddingBottom(10).Text("An excess is the amount you must pay in the event of any claim, regardless of who is to blame for an incident. However, there may be additional excess terms applied highlighted below in Additional excesses for young or inexperienced drivers, or shown in the attached Schedule of Endorsements.").FontSize(8);

                        column.Item().DefaultTextStyle(x => x.FontSize(7)).Table(table =>
                        {

                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                // Top Header Row -  these 5 cols span two rows
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("Vehicle Type");
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("Registration Number");
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("CC");
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("GVW");
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("No. of Seats");

                                // Excess spans 3 columns
                                header.Cell().ColumnSpan(3).Element(HeaderStyle).AlignCenter().Text("Excess");

                                // (subheaders)
                                header.Cell().Element(HeaderStyle).Text("Accidental Damage");
                                header.Cell().Element(HeaderStyle).Text("Fire & Theft");
                                header.Cell().Element(HeaderStyle).Text("Windscreen");
                            });

                            static IContainer HeaderStyle(IContainer container)
                                => container
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Grey.Medium)
                                    .Background(Colors.Grey.Lighten3)
                                    .PaddingVertical(6)
                                    .PaddingHorizontal(4)
                                    .AlignMiddle()
                                    .DefaultTextStyle(x => x
                                        .FontSize(8)
                                        .SemiBold()
                                    );
                            static IContainer CellStyle(IContainer container)
                                => container
                                    .BorderBottom(0.5f)
                                    .BorderColor(Colors.Grey.Lighten1)
                                    .PaddingVertical(5)
                                    .PaddingHorizontal(4)
                                    .AlignMiddle()
                                    .DefaultTextStyle(x => x
                                        .FontSize(8)
                                    );

                            // cars row
                            table.Cell().Element(CellStyle).Text("Cars");
                            table.Cell().Element(CellStyle).Text("ALL");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<GVW>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text($"[acc dam cost]");
                            table.Cell().Element(CellStyle).Text($"[f&t cost]");
                            table.Cell().Element(CellStyle).Text($"[windscreen cost]");

                            // vans row
                            table.Cell().Element(CellStyle).Text("Vans");
                            table.Cell().Element(CellStyle).Text("ALL");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<GVW>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text($"[acc dam cost]");
                            table.Cell().Element(CellStyle).Text($"[f&t cost]");
                            table.Cell().Element(CellStyle).Text($"[windscreen cost]");

                            // minibus row
                            table.Cell().Element(CellStyle).Text("Minibuses");
                            table.Cell().Element(CellStyle).Text("ALL");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<GVW>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text($"[acc dam cost]");
                            table.Cell().Element(CellStyle).Text($"[f&t cost]");
                            table.Cell().Element(CellStyle).Text($"[windscreen cost]");

                            // hgv row
                            table.Cell().Element(CellStyle).Text("HGVs");
                            table.Cell().Element(CellStyle).Text("ALL");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("<<GVW>>");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text($"[acc dam cost]");
                            table.Cell().Element(CellStyle).Text($"[f&t cost]");
                            table.Cell().Element(CellStyle).Text($"[windscreen cost]");
                        });



                        column.Item().PageBreak();
                    // --------------------- END OF PAGE 2 ---------------------



                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Schedule of Endorsments").Bold();

                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Endorsements Applicable").Bold();

                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Where a value is shown below, this refers to information relevant to an endorsement such as, but not restricted to, an excess amount, driver or security device.");

                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Endorsements Applicable to Specific Vehicles").Bold();

                        column.Item().DefaultTextStyle(x => x.FontSize(7)).Table(table =>
                        {

                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();

                            });

                            table.Header(header =>
                            {
                                // Top Header Row -  these 5 cols span two rows
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("Registration Number");
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("Endorsement Number");
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("Description");
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("Value");
                                header.Cell().RowSpan(2).Element(HeaderStyle).Text("Specified Driver(s)");
                            });

                            static IContainer HeaderStyle(IContainer container)
                                => container
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Grey.Medium)
                                    .Background(Colors.Grey.Lighten3)
                                    .PaddingVertical(6)
                                    .PaddingHorizontal(4)
                                    .AlignMiddle()
                                    .DefaultTextStyle(x => x
                                        .FontSize(8)
                                        .SemiBold()
                                    );
                            static IContainer CellStyle(IContainer container)
                                => container
                                    .BorderBottom(0.5f)
                                    .BorderColor(Colors.Grey.Lighten1)
                                    .PaddingVertical(5)
                                    .PaddingHorizontal(4)
                                    .AlignMiddle()
                                    .DefaultTextStyle(x => x
                                        .FontSize(8)
                                    );

                            table.Cell().Element(CellStyle).Text("All, All, All");
                            table.Cell().Element(CellStyle).Text("009");
                            table.Cell().Element(CellStyle).Text("Deleted Sections");
                            table.Cell().Element(CellStyle).Text("Contigent Liability part of this policy is deleted and does not apply");
                            table.Cell().Element(CellStyle).Text("");

                            table.Cell().Element(CellStyle).Text("All, All, All");
                            table.Cell().Element(CellStyle).Text("Z120");
                            table.Cell().Element(CellStyle).Text("Exclusion of vehicles exceeding ABI group");
                            table.Cell().Element(CellStyle).Text("39");
                            table.Cell().Element(CellStyle).Text("");

                            table.Cell().Element(CellStyle).Text("All vehicles");
                            table.Cell().Element(CellStyle).Text("Z419");
                            table.Cell().Element(CellStyle).Text("TTS360 Delegated Claims Handling");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("");

                            table.Cell().Element(CellStyle).Text("All, All, All");
                            table.Cell().Element(CellStyle).Text("Z86");
                            table.Cell().Element(CellStyle).Text("Static risk");
                            table.Cell().Element(CellStyle).Text("");
                            table.Cell().Element(CellStyle).Text("");

                            table.Cell().Element(CellStyle).Text("All, All, All");
                            table.Cell().Element(CellStyle).Text("Z98");
                            table.Cell().Element(CellStyle).Text("Conversion");
                            table.Cell().Element(CellStyle).Text("25% and/or £1500");
                            table.Cell().Element(CellStyle).Text("");

                        });


                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Endorsement Appendix").Bold();

                        column.Item().PaddingTop(10).PaddingBottom(10).Text("009 - Deleted sections").Bold();
                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Any section or part of a section shown by a number or description against this endorsement does not apply to this insurance.");

                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Z120 - Exclusions of vehicles exceeding ABI group").Bold();
                        column.Item().PaddingTop(10).PaddingBottom(10).Text("We will not provide any cover under this policy in respect of any private motor car exceeding the ABI Vehicle Group Rating shown against this endorsement that is owned or operated by you for self-drive hire purposes.");

                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Z419 - TTS360 Delegated Claims Handling").Bold();
                        column.Item().PaddingTop(10).PaddingBottom(10).Text("This endorsement is to confirm that the Underwriter of your policy, ERS (part of IQUW Group) authorises TTS360 (Total Transparent Solutions Limited) as Delegated Claims Administrator.");
                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Please report all new claims to TTS360, Parkway House, Second Avenue, Centrum One Hundred, Burton-on-Trent, Staffordshire. DE14 2WF. Telephone 0333 207 9654, E-mail urg-incidents@tts360.co.uk");

                        column.Item().PaddingTop(10).PaddingBottom(10).Text("Z86 - Static risk").Bold();







                    }); // closing brakctes for page content




                    

                });
            });


            // THIS enables live preview
            policyDocument.ShowInCompanion();

            return policyDocument.GeneratePdf();
        }
    }
}
