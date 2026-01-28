Imports System.IO
Public Class frmPencomXML
    Dim clientInfo As New ArrayList
    Dim totalClient_unknown As New ArrayList

Protected Function getNewCFIForm() As DataTable


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=Enpower40DB;Initial Catalog=EnpowerV4;User ID=ibs; Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()

            Dim myPCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection

            Dim mycon As New SqlClient.SqlConnection
            mycon.ConnectionString = cont_string
            mycon.Open()

          '  mycon = db.getConnection("ECRS_CFI")

            Try

                Dim MyDataAdapter As SqlClient.SqlDataAdapter

            MyDataAdapter = New SqlClient.SqlDataAdapter("select top 1 Date_Document_Signed,id,PENCOM_PIN1,BVN_Number,NIN_Number,Title,b.LastName ,b.FirstName ,b.MiddleName ,b.MaidenName,b.Sex [Gender] ,Marital_Status ,(select Code  from Country where CountryID = b.CountryOfOriginID) Nationality ,case when ((select d.LgaName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.LGAOfOriginID) IS NULL OR (select E.StateName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.LGAOfOriginID) IS NULL ) THEN (select code from state s where s.statename = state_of_origin ) else (select code from state where stateid = b.StateOfOriginID) end [State_of_Origin] ,case when ((select d.LgaName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.LGAOfOriginID) IS NULL OR (select E.StateName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.LGAOfOriginID) IS NULL ) THEN (select d.Code from LGA d, state s WHERE s.stateid=d.stateid and statename = State_of_Origin and LGANAME=a.lga ) else (select d.Code from LGA d ,state e where d.StateID = e.StateID and LgaID = b.LGAOfOriginID) end [lga] ,b.dateofbirth [Date_of_Birth] ,Place_of_Birth ,b.email Personal_Email_Address ,mobile [Mobile_Phone_Number] ,PO_Box_PMB , (select Code  from Country where CountryID = b.ResidentialCountryID)[Country_Code],(select Code  from Country where CountryID = b.ResidentialCountryID) [Country_of_Residence] , case when ((select d.LgaName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.ResidentialLGAID) IS NULL OR (select E.StateName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.ResidentialLGAID) IS NULL ) THEN (select code from state s where s.statename = Residential_State ) else (select code from state where stateid = b.ResidentialStateID) end [Residential_State],case when ((select d.LgaName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.ResidentialLGAID) IS NULL OR (select E.StateName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.ResidentialLGAID) IS NULL ) THEN (select d.Code from LGA d, state s WHERE s.stateid=d.stateid and statename = Residential_State and LGANAME=a.Residential_LGA ) else (select d.Code from LGA d ,state e where d.StateID = e.StateID and LgaID = b.ResidentialLGAID) end [Residential_LGA] ,Village_Town_City ,Street_Name ,House_No_Name ,0 ResidZipCode,Sector_Classification,(select case when isnull((select EmployerCode from employer where EmployerName = Employer_Name_in_full),'')<> '' then (select EmployerCode from employer where EmployerName = Employer_Name_in_full)  else (select EmployerCode from employer a,employee b where rsapin = PENCOM_PIN1 and a.EmployerID = b.EmployerID ) end) Employer_Code,Employers_Current_Business_Location,(select Code  from Country where CountryID = b.OfficeCountryID) Employer_Country,case when ((select d.LgaName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.OfficeLGAID) IS NULL OR select E.StateName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.OfficeLGAID) IS NULL ) THEN (select code from state s where s.statename = Employer_State ) else (select code from state where stateid = b.OfficeStateID) end [Employer_State], case when ((select d.LgaName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.OfficeLGAID) IS NULL OR (select E.StateName  from LGA d ,state e where d.StateID = e.StateID and LgaID = b.OfficeLGAID) IS NULL ) THEN (select d.Code from LGA d, state s WHERE s.stateid=d.stateid and statename = Employer_State and LGANAME=a.Employer_LGA ) else (select d.Code from LGA d ,state e where d.StateID = e.StateID and LgaID = b.OfficeLGAID) end [Employer_LGA],isnull(b.officeTown,Employer_Village_Town_City) [Employer_Village_Town_City],isnull(Employer_Street_Name,PostalAddress1) Employer_Street_Name,isnull(b.PostingHouseNo,'') Employer_Building_No_Name,Employer_Postcode,Employer_PO_Box_PMB,isnull(b.OfficePhoneNo,'') Employer_PhoneNumber, (select Description  from Sector  where SectorID = sector_Classification) Nature_of_Business_Informal_Sector_Only,isnull(Date_of_Employment_Private_Sector,[Date_of_Employment_Private Sector]) ,isnull(FirstEmploymentDate,DateOfConfirmation) [Date_of_First_Appointment_Public_Sector],isnull(DateOfConfirmation,FirstEmploymentDate) [Date_of_Current_Appointment_Public_Sector],NOK_Title,NOK_Gender,NOK_Surname, NOK_FirstName,NOK_Middle_Name, (select Value from Relationships where relationshipID = employeerelationshipID) NOK_Relationship ,(select Code  from Country where CountryID = c.CountryOfOriginID) NOK_Country_Code ,(select Code  from Country where CountryID = c.ResidentialCountryID) NOK_Country_of_Residence ,case when ((select d.LgaName  from LGA d ,state e where d.StateID = e.StateID and LgaID = c.ResidentialLGAID) IS NULL OR (select E.StateName  from LGA d ,state e where d.StateID = e.StateID and LgaID = c.ResidentialLGAID) IS NULL ) THEN (select code from state s where s.statename = NOK_State_of_Residence ) else (select code from state where stateid = c.ResidentialStateID) end [NOK_State_of_Residence], case when ((select d.LgaName  from LGA d ,state e where d.StateID = e.StateID and LgaID = c.ResidentialLGAID) IS NULL OR (select E.StateName  from LGA d ,state e where d.StateID = e.StateID and LgaID = c.ResidentialLGAID) IS NULL ) THEN (select d.Code from LGA d, state s WHERE s.stateid=d.stateid and statename = NOK_State_of_Residence and LGANAME=a.NOK_LGA ) else (select d.Code from LGA d ,state e where d.StateID = e.StateID and LgaID = c.ResidentialLGAID) end [NOK_LGA], NOK_Village_Town_City ,NOK_Street_Name,NOK_House_No_Name ,NOK_Postcode_Zipcode,NOK_PO_Box_PMB,NOK_Email_Address,NOK_Mobile_Number,Passport_Photo ,Contributors_Signature,PAGE_IMAGES from [dbo].[CFI_Forms] a, employee b, nextofkin c where b.RSApin = PENCOM_PIN1 and b.Employeeid = c.EmployeeID and Status= 4 and isnull(NIN_Number ,'') <>'' and isnull(b.OfficePhoneNo,'') <> '' and len(isnull(NIN_Number,''))=11  and isnull(NOK_Village_Town_City,'') <> '' and NIN_Number <> '0' and NIN_Number <> '00000000000' and datesenttopencom is null and isnull(b.PostingHouseNo,'') <> '' and (select Code  from Country where CountryID = b.CountryOfOriginID) > '' ", mycon)
            'and NIN_Number = '26097850910'

            MyDataAdapter.SelectCommand.CommandType = CommandType.Text

                'MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@txtappcode",
                '    SqlDbType.VarChar))
                'MyDataAdapter.SelectCommand.Parameters("@txtappcode").Value = applicationCode

                dsUser = New DataSet()
                MyDataAdapter.Fill(dsUser, "CFI_Forms")
                dtUser = dsUser.Tables("CFI_Forms")
                mycon.Close()



        Catch Ex As Exception
                'MsgBox("" & Ex.Message)
            Finally

            End Try
        Return dtUser
    End Function



    'Protected Sub registrationRecapture()
    '        '  Try
    '        Dim dtReacapture As New DataTable, i As Integer = 0
    '        Dim RecaptureRequest As New RecaptureRequest
    '        Dim RecaptureRequestHeader As New RecaptureRequestHeader

    '        Dim RecaptureRequestContributor As New RecaptureRequestContributor
    '        Dim RecaptureContributorBiometric As New RecaptureRequestContributorBiometric
    '        Dim RecaptureRequestContributorEmploymentRecord As New RecaptureRequestContributorEmploymentRecord
    '        Dim RecaptureRequestContributorNOK As New RecaptureRequestContributorNextOfKinDetail
    '        Dim RecaptureRequestContributorPData As New RecaptureRequestContributorPersonalData

    '        dtReacapture = getNewCFIForm()




    '        If dtReacapture.Rows.Count > 0 Then

    '            RecaptureRequestHeader.pfaCode = "023"
    '            RecaptureRequestHeader.requestCode = RecaptureRequestHeaderRequestCode.ECRSRR01
    '            RecaptureRequest.header = RecaptureRequestHeader

    '            Dim RecaptureRequestContributorlst(0 To dtReacapture.Rows.Count - 1) As RecaptureRequestContributor


    '            Do While i < dtReacapture.Rows.Count

    '                RecaptureRequestContributor = New RecaptureRequestContributor
    '                RecaptureRequestContributorPData = New RecaptureRequestContributorPersonalData
    '                RecaptureRequestContributorEmploymentRecord = New RecaptureRequestContributorEmploymentRecord
    '                RecaptureRequestContributorNOK = New RecaptureRequestContributorNextOfKinDetail
    '                RecaptureContributorBiometric = New RecaptureRequestContributorBiometric


    '                RecaptureRequestContributorPData.bvn = dtReacapture.Rows(i).Item("BVN_Number").ToString
    '                RecaptureRequestContributorPData.dateOfBirth = DateTime.Parse(dtReacapture.Rows(i).Item("Date_of_Birth")).ToString("yyyy-MM-dd")
    '                RecaptureRequestContributorPData.email = dtReacapture.Rows(i).Item("Personal_Email_Address").ToString
    '                RecaptureRequestContributorPData.firstName = dtReacapture.Rows(i).Item("FirstName").ToString

    '                If dtReacapture.Rows(i).Item("Gender") = "M" Then
    '                    RecaptureRequestContributorPData.gender = RecaptureRequestContributorPersonalDataGender.M
    '                Else
    '                    RecaptureRequestContributorPData.gender = RecaptureRequestContributorPersonalDataGender.F
    '                End If
    '                Dim st As New States, stLGA As New LGA

    '                RecaptureRequestContributorPData.stateOfOriginCode = st.getStateCode(dtReacapture.Rows(i).Item("State_of_Origin")).ToString

    '                RecaptureRequestContributorPData.localGovernmentOfOriginCode = stLGA.getLGACode(dtReacapture.Rows(i).Item("LGA"), st.getStateID(dtReacapture.Rows(i).Item("State_of_Origin"))).ToString

    '                RecaptureRequestContributorPData.maidenOrFormerName = dtReacapture.Rows(i).Item("MaidenName").ToString

    '                Select Case dtReacapture.Rows(i).Item("Marital_Status").ToString

    '                    Case Is = "SG"
    '                        RecaptureRequestContributorPData.maritalStatus = RecaptureRequestContributorPersonalDataMaritalStatus.SG
    '                    Case Is = "SP"
    '                        RecaptureRequestContributorPData.maritalStatus = RecaptureRequestContributorPersonalDataMaritalStatus.SP
    '                    Case Is = "MD"
    '                        RecaptureRequestContributorPData.maritalStatus = RecaptureRequestContributorPersonalDataMaritalStatus.MD

    '                    Case Is = "DV"
    '                        RecaptureRequestContributorPData.maritalStatus = RecaptureRequestContributorPersonalDataMaritalStatus.DV

    '                    Case Is = "WD"
    '                        RecaptureRequestContributorPData.maritalStatus = RecaptureRequestContributorPersonalDataMaritalStatus.WD
    '                    Case Else
    '                        RecaptureRequestContributorPData.maritalStatus = RecaptureRequestContributorPersonalDataMaritalStatus.SG
    '                End Select


    '                RecaptureRequestContributorPData.middleName = dtReacapture.Rows(i).Item("MiddleName").ToString

    '                If dtReacapture.Rows(i).Item("Nationality").ToString = "NIGERIA" Or dtReacapture.Rows(i).Item("Nationality").ToString = "NIGERIAN" Then
    '                    RecaptureRequestContributorPData.nationality = "NG"
    '                Else

    '                End If


    '                RecaptureRequestContributorPData.nigeriaOrAbroad = RecaptureRequestContributorPersonalDataNigeriaOrAbroad.N
    '                If dtReacapture.Rows(i).Item("Country_Code").ToString = "234" Then
    '                    RecaptureRequestContributorPData.residenceCountryCode = "NG"
    '                Else
    '                    RecaptureRequestContributorPData.residenceCountryCode = ""
    '                End If


    '                RecaptureRequestContributorPData.nin = dtReacapture.Rows(i).Item("NIN_Number").ToString


    '                RecaptureRequestContributorPData.phoneNumber = dtReacapture.Rows(i).Item("Mobile_Phone_Number").ToString
    '                RecaptureRequestContributorPData.placeOfBirth = dtReacapture.Rows(i).Item("Place_of_Birth").ToString
    '                RecaptureRequestContributorPData.poBox = dtReacapture.Rows(i).Item("PO_Box_PMB").ToString



    '                RecaptureRequestContributorPData.residenceHouseNameOrNumber = dtReacapture.Rows(i).Item("House_No_Name").ToString
    '                RecaptureRequestContributorPData.residenceLocalGovernmentCode = stLGA.getLGACode(dtReacapture.Rows(i).Item("Residential_LGA"), st.getStateID(dtReacapture.Rows(i).Item("Residential_State"))).ToString

    '                RecaptureRequestContributorPData.residenceStateCode = st.getStateCode(dtReacapture.Rows(i).Item("Residential_State")).ToString

    '                If dtReacapture.Rows(i).Item("Street_Name").ToString.Length > 40 Then
    '                    RecaptureRequestContributorPData.residenceStreetName = dtReacapture.Rows(i).Item("Street_Name").ToString.Substring(0, 40)
    '                Else
    '                    RecaptureRequestContributorPData.residenceStreetName = dtReacapture.Rows(i).Item("Street_Name").ToString
    '                End If



    '                RecaptureRequestContributorPData.residenceTownCity = dtReacapture.Rows(i).Item("Village_Town_City").ToString
    '                RecaptureRequestContributorPData.residenceZipCode = dtReacapture.Rows(i).Item("ResidZipCode").ToString
    '                RecaptureRequestContributorPData.rsaPin = dtReacapture.Rows(i).Item("PENCOM_PIN1").ToString
    '                RecaptureRequestContributorPData.rsaStatus = RecaptureRequestContributorPersonalDataRsaStatus.R
    '                RecaptureRequestContributorPData.surname = dtReacapture.Rows(i).Item("LastName").ToString


    '                Select Case dtReacapture.Rows(i).Item("Title").ToString
    '                    Case Is = "MR"
    '                        RecaptureRequestContributorPData.title = RecaptureRequestContributorPersonalDataTitle.Mr
    '                    Case Is = "MRS"
    '                        RecaptureRequestContributorPData.title = RecaptureRequestContributorPersonalDataTitle.Mrs
    '                    Case Is = "MISS"
    '                        RecaptureRequestContributorPData.title = RecaptureRequestContributorPersonalDataTitle.Miss
    '                    Case Is = "MS"
    '                        RecaptureRequestContributorPData.title = RecaptureRequestContributorPersonalDataTitle.Ms
    '                End Select


    '                RecaptureRequestContributorNOK.email = dtReacapture.Rows(i).Item("NOK_Email_Address").ToString
    '                RecaptureRequestContributorNOK.firstName = dtReacapture.Rows(i).Item("NOK_FirstName").ToString

    '                If dtReacapture.Rows(i).Item("NOK_Gender") = "F" Then

    '                    RecaptureRequestContributorNOK.gender = RecaptureRequestContributorNextOfKinDetailGender.F

    '                ElseIf dtReacapture.Rows(i).Item("NOK_Gender") = "M" Then

    '                    RecaptureRequestContributorNOK.gender = RecaptureRequestContributorNextOfKinDetailGender.M

    '                End If


    '                RecaptureRequestContributorNOK.middleName = dtReacapture.Rows(i).Item("NOK_Middle_Name").ToString

    '                If dtReacapture.Rows(i).Item("NOK_Country_of_Residence") = "NIGERIA" Then
    '                    RecaptureRequestContributorNOK.nigeriaOrAbroad = RecaptureRequestContributorNextOfKinDetailNigeriaOrAbroad.N
    '                    RecaptureRequestContributorNOK.residenceCountryCode = "NG"
    '                Else
    '                    RecaptureRequestContributorNOK.nigeriaOrAbroad = RecaptureRequestContributorNextOfKinDetailNigeriaOrAbroad.A
    '                End If




    '                RecaptureRequestContributorNOK.phoneNumber = dtReacapture.Rows(i).Item("NOK_Mobile_Number").ToString
    '                RecaptureRequestContributorNOK.poBox = dtReacapture.Rows(i).Item("NOK_PO_Box_PMB").ToString

    '                RecaptureRequestContributorNOK.relationship = dtReacapture.Rows(i).Item("NOK_Relationship").ToString


    '                If dtReacapture.Rows(i).Item("NOK_House_No_Name").ToString.Length > 40 Then
    '                    RecaptureRequestContributorNOK.residenceHouseNumber = dtReacapture.Rows(i).Item("NOK_House_No_Name").ToString.Substring(0, 40)
    '                Else
    '                    RecaptureRequestContributorNOK.residenceHouseNumber = dtReacapture.Rows(i).Item("NOK_House_No_Name").ToString
    '                End If






    '                RecaptureRequestContributorNOK.residenceLocalGovernmentCode = stLGA.getLGACode(dtReacapture.Rows(i).Item("NOK_LGA").ToString, st.getStateID(dtReacapture.Rows(i).Item("NOK_State_of_Residence").ToString))

    '                RecaptureRequestContributorNOK.residenceStateCode = st.getStateCode(dtReacapture.Rows(i).Item("NOK_State_of_Residence").ToString)

    '                RecaptureRequestContributorNOK.residenceStreetName = dtReacapture.Rows(i).Item("NOK_Street_Name").ToString
    '                RecaptureRequestContributorNOK.residenceTownCity = dtReacapture.Rows(i).Item("NOK_Village_Town_City").ToString
    '                RecaptureRequestContributorNOK.surname = dtReacapture.Rows(i).Item("NOK_Surname").ToString

    '                Select Case dtReacapture.Rows(i).Item("NOK_Title").ToString
    '                    Case Is = "MR"
    '                        RecaptureRequestContributorNOK.title = RecaptureRequestContributorNextOfKinDetailTitle.Mr
    '                    Case Is = "MRS"
    '                        RecaptureRequestContributorNOK.title = RecaptureRequestContributorNextOfKinDetailTitle.Mrs
    '                    Case Is = "MISS"
    '                        RecaptureRequestContributorNOK.title = RecaptureRequestContributorNextOfKinDetailTitle.Miss
    '                    Case Is = "MS"
    '                        RecaptureRequestContributorNOK.title = RecaptureRequestContributorNextOfKinDetailTitle.Ms
    '                End Select

    '                If dtReacapture.Rows(i).Item("NOK_Postcode_Zipcode").ToString.Length > 10 Then
    '                    RecaptureRequestContributorNOK.zipCode = dtReacapture.Rows(i).Item("NOK_Postcode_Zipcode").ToString.Substring(0, 10)
    '                Else
    '                    RecaptureRequestContributorNOK.zipCode = dtReacapture.Rows(i).Item("NOK_Postcode_Zipcode").ToString
    '                End If


    '                If dtReacapture.Rows(i).Item("Employer_Building_No_Name").ToString.Length > 40 Then
    '                    RecaptureRequestContributorEmploymentRecord.buildingNameOrNumber = dtReacapture.Rows(i).Item("Employer_Building_No_Name").ToString.Substring(0, 40)
    '                Else
    '                    RecaptureRequestContributorEmploymentRecord.buildingNameOrNumber = dtReacapture.Rows(i).Item("Employer_Building_No_Name").ToString
    '                End If




    '                'AND Employer_Country IN ('NIGERIA' ,'NG','NIG','234','+234')

    '                If dtReacapture.Rows(i).Item("Employer_Country").ToString = "NIGERIA" Or dtReacapture.Rows(i).Item("Employer_Country").ToString = "NG" Or dtReacapture.Rows(i).Item("Employer_Country").ToString = "NIG" Or dtReacapture.Rows(i).Item("Employer_Country").ToString = "234" Or dtReacapture.Rows(i).Item("Employer_Country").ToString = "+234" Then

    '                    RecaptureRequestContributorEmploymentRecord.countryCode = "NG"
    '                Else
    '                    RecaptureRequestContributorEmploymentRecord.countryCode = ""
    '                End If




    '                If IsDBNull(dtReacapture.Rows(i).Item("Date_of_Current_Appointment_Public_Sector")) = True Then
    '                    RecaptureRequestContributorEmploymentRecord.dateOfCurrentEmployment = Now.Date
    '                    RecaptureRequestContributorEmploymentRecord.dateOfCurrentEmploymentSpecified = False
    '                Else
    '                    RecaptureRequestContributorEmploymentRecord.dateOfCurrentEmployment = DateTime.Parse(dtReacapture.Rows(i).Item("Date_of_Current_Appointment_Public_Sector")).ToString("yyyy-MM-dd")
    '                    RecaptureRequestContributorEmploymentRecord.dateOfCurrentEmploymentSpecified = True
    '                End If


    '                If IsDBNull(dtReacapture.Rows(i).Item("Date_of_First_Appointment_Public_Sector")) = True Then

    '                    RecaptureRequestContributorEmploymentRecord.dateOfFirstAppointment = Now.Date
    '                    RecaptureRequestContributorEmploymentRecord.dateOfFirstAppointmentSpecified = False

    '                Else

    '                    RecaptureRequestContributorEmploymentRecord.dateOfFirstAppointment = DateTime.Parse(dtReacapture.Rows(i).Item("Date_of_First_Appointment_Public_Sector")).ToString("yyyy-MM-dd")
    '                    RecaptureRequestContributorEmploymentRecord.dateOfFirstAppointmentSpecified = True

    '                End If



    '                RecaptureRequestContributorEmploymentRecord.employerCode = dtReacapture.Rows(i).Item("Employer_Code").ToString

    '                RecaptureRequestContributorEmploymentRecord.localGovernmentCode = stLGA.getLGACode(dtReacapture.Rows(i).Item("Employer_LGA").ToString, st.getStateID(dtReacapture.Rows(i).Item("Employer_State").ToString))

    '                RecaptureRequestContributorEmploymentRecord.natureOfBusiness = dtReacapture.Rows(i).Item("Nature_of_Business_Informal_Sector_Only").ToString
    '                RecaptureRequestContributorEmploymentRecord.nigeriaOrAbroad = RecaptureRequestContributorEmploymentRecordNigeriaOrAbroad.N


    '                If dtReacapture.Rows(i).Item("Employer_PhoneNumber").ToString = "" Then
    '                    RecaptureRequestContributorEmploymentRecord.phoneNumber = ""
    '                Else
    '                    RecaptureRequestContributorEmploymentRecord.phoneNumber = dtReacapture.Rows(i).Item("Employer_PhoneNumber").ToString
    '                End If



    '                RecaptureRequestContributorEmploymentRecord.poBox = dtReacapture.Rows(i).Item("Employer_PO_Box_PMB").ToString


    '                RecaptureRequestContributorEmploymentRecord.sectorClass = dtReacapture.Rows(i).Item("Employer_Code").ToString.Substring(0, 2)
    '                RecaptureRequestContributorEmploymentRecord.stateCode = st.getStateCode(dtReacapture.Rows(i).Item("Employer_State").ToString)
    '                RecaptureRequestContributorEmploymentRecord.streetName = dtReacapture.Rows(i).Item("Employer_Street_Name").ToString
    '                RecaptureRequestContributorEmploymentRecord.townCity = dtReacapture.Rows(i).Item("Employer_Village_Town_City").ToString
    '                RecaptureRequestContributorEmploymentRecord.zipCode = dtReacapture.Rows(i).Item("Employer_Postcode").ToString




    '                Dim filePath_Passport, filePath_Signature, filePath_Consent As String

    '                filePath_Passport = "\\abbyysvr\xampp\htdocs\CFI_Forms\"



    '                filePath_Passport = "\\abbyysvr\xampp\htdocs\CFI_Forms\" & dtReacapture.Rows(i).Item("PENCOM_PIN1").ToString() & "_Passport_Photo_1.jpg"
    '                filePath_Signature = "\\abbyysvr\xampp\htdocs\CFI_Forms\" & dtReacapture.Rows(i).Item("PENCOM_PIN1").ToString() & "_Signature_1.jpg"
    '                filePath_Consent = "\\CAMUNDASVR\DRE_ConsentForm\" & dtReacapture.Rows(i).Item("PENCOM_PIN1").ToString() & "_Consent.jpg"











    '                RecaptureRequestContributor.formNumber = dtReacapture.Rows(i).Item("ID").ToString
    '                RecaptureRequestContributor.dateOfRecapture = DateTime.Parse(dtReacapture.Rows(i).Item("Date_Document_Signed")).ToString("yyyy-MM-dd")


    '                If File.Exists(filePath_Passport) = True And File.Exists(filePath_Signature) = True And File.Exists(filePath_Signature) = True Then


    '                    RecaptureContributorBiometric.picture = getImageToArray(filePath_Passport)
    '                    RecaptureContributorBiometric.signature = getImageToArray(filePath_Signature)
    '                    RecaptureContributorBiometric.consentForm = getImageToArray(filePath_Consent)


    '                    RecaptureRequestContributor.biometric = RecaptureContributorBiometric
    '                    RecaptureRequestContributor.employmentRecord = RecaptureRequestContributorEmploymentRecord
    '                    RecaptureRequestContributor.nextOfKinDetail = RecaptureRequestContributorNOK
    '                    RecaptureRequestContributor.personalData = RecaptureRequestContributorPData

    '                    RecaptureRequestContributorlst(i) = RecaptureRequestContributor


    '                Else

    '                End If





    '                i = i + 1

    '            Loop

    '            RecaptureRequest.body = RecaptureRequestContributorlst

    '            Dim _FilePath As String = Path.GetDirectoryName(Reflection.Assembly.GetExecutingAssembly().Location)
    '            Dim memory As New IO.MemoryStream()
    '            Dim ns As New Xml.Serialization.XmlSerializerNamespaces()
    '            ns.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance")
    '            ns.Add("noNamespaceSchemaLocation", "ContributorRegistrationRequest.xsd")

    '            Dim xmlDoc As String = _FilePath & "\ContributorRegistrationRequest_Auto.xml"

    '            Dim serializer As New Xml.Serialization.XmlSerializer(RecaptureRequest.GetType())

    '            Dim writer As New IO.StreamWriter(xmlDoc)
    '            serializer.Serialize(writer, RecaptureRequest, ns)
    '            writer.Close()


    '        Else

    '        End If


    '        'Catch ex As Exception
    '        '    MsgBox("" & ex.Message)
    '        'End Try
    '    End Sub


    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click

        'Dim d_ate As Date = Me.txtdate.Text
        '        Dim d As String = Format(Today, "MM-dd-yyy")

        'Format(d_ate, "yyy-MM-dd")
        'MsgBox("" & d_ate)
        'Dim mm As New eFleetMaster
        'mm.sendMail()




        generate()
    End Sub
    Private Sub generate()
        ''' MFR500()
    ' mfr550Updated()
        'MFR551Updated()
         MFR500b()
        ' MFR501b()
        ' MFR501()
        ' MFR550b()
        ' MFR551bb()
       ' MFR560()
       '  MFR600()
        'QAR1100()
        'QAR1200()
        '  QAR1300()
        ' MFR500backup()
         QAR2000()
        ' MFR208()
        'MFR205()
        'MFR116()
        'MFR129()
    End Sub
    Private Sub mfr550Updated()


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim ClientAddy As String
        Dim empcode As String
        Dim totalPart_unknown As Integer = 0
        Dim tpartno As Integer = 0
        cmdUser.CommandTimeout = 1000
        cmdUser = conn.CreateCommand
        Try
            

            sql = "select distinct top 100 pkilcientid as pkiClientid,employer_name as employer_name,employer_code as employer_code,EmployerAddress,partCount,Amount from moneybook_fund.dbo.mfr550 where employer_code not in ('PR0000724744','PR0000023079','PR0000038328','PR0000023336','LWFIRM000556','PRSCH0001176','LWFIRM000040','PRSCH0001909','LWFIRM000156','PRSCH0001177','PRSCH0001724','PR0002008607','PR0000024210','PR0000051954','PR0000627541','PRSCH0002554','PU000044B012','PR0000288974','PR0000020439','PR0002002768','PR0000343148','PU000020F013','PRHOSP000297','UNIONS001280','PR0000193497','PR0000012356','PR0000615022','PRSCH0002702','PR0000056527','PU000043A004','PR0000066366','PRSCH0001784','PR0000023264','PR0002000984','PU000036F004','LWFIRM000132','UNIONS001629','PR0000637579','PR0000034866','PR0000013455','PR0000642134','LWFIRM000041','PR0000017075','PRSCH0001543','PR0000025817','LWFIRM000040','UNIONS000420','PR0000653457','PR0000642885','PR0000616096','PR0000621179','PU000038A001','STNGMIN00013','PU000063B012','PR0000657744','STOGSCH00016','PR0000092709','PR0000667768','PR0000041096','PR0000046188','STOGSCH00717','STKDSCH00001','PRSCH0000731','PR0000008206','PR0000222373','PR0000030522','PR0000068802','PR0000015620','PR0000071487','PR0000021570','PR0000064021','UNIONS000159','PR0000117656','PR0000073396','PR0000019454','PR0000470961','PU000036C015','PU000036C019','PU000036C017','PU000036C020','PU000032E007','PRSCH0000186','PR0002000136','PRSCH0000785','PU000025B012','PU000036C019','PU000036C017','PU000036C020','PU000032E007','PRSCH0000872','PRSCH0000348','PR0000387710','PU0000300015','PR0000691554','STKDSCH00016' ) order by employer_name"




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr550")
            dtUser = dsUser.Tables("mfr550")
            Dim unknown_partname As New ArrayList
            Dim unknown_partpin As New ArrayList
            Dim m As Integer = 0
            Dim total_unknown As Integer = 0
            totalClient_unknown.Clear()
            Do While j < dtUser.Rows.Count

                Reporttotal = Reporttotal + dtUser.Rows(j).Item("Amount")               

                j = j + 1
            Loop

            'unknown_partname.TrimToSize()


        j = 0


            'Reporttotal = Reporttotal + (totalPart_unknown * totalAmt)

        Dim d_ate As Date = Me.txtdate.Value
        Dim oWrite As System.IO.StreamWriter
        oWrite = File.CreateText("C:\MFR550.xml")

        oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
        oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
        oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_039.xsd"">")

        oWrite.WriteLine("<REPORT_HEADER>")
        oWrite.WriteLine("<REPORT_CODE>" & "MFR550" & "</REPORT_CODE>")
        oWrite.WriteLine("<REPORT_NAME>" & "RETURN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
        oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
        oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
        oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
        oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
        oWrite.WriteLine("</REPORT_HEADER>")
        oWrite.WriteLine("<REPORT_DATA>")
            Do While i < dtUser.Rows.Count




                partno = dtUser.Rows(i).Item("partCount")

                Dim z As Integer = 0, totalExpected As Double = 0


                totalExpected = dtUser.Rows(i).Item("Amount")


                If dtUser.Rows(i).Item("EmployerAddress").ToString = "" Then
                    ClientAddy = "N/A"
                ElseIf dtUser.Rows(i).Item("EmployerAddress").ToString <> "" Then
                    ClientAddy = dtUser.Rows(i).Item("EmployerAddress").ToString
                    ClientAddy = ClientAddy.Replace("'", "")
                    ClientAddy = ClientAddy.Replace("&", "/")
                End If




                Dim empName As String = ""
                empName = dtUser.Rows(i).Item("employer_name")
                empName = empName.Replace("&", "&amp;")
                empcode = dtUser.Rows(i).Item("employer_code")

                If empcode.Length > 6 Then

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & empcode & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>" & ClientAddy & "</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & partno & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                    
                    oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format(totalExpected, "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")

                    oWrite.WriteLine("</ITEMS_DATA>")
                    '  i = i + 1
                    sn = sn + 1
                    tpartno = tpartno + partno
                Else
                    'i = i + 1
                End If



                'total_unknown

                If i = dtUser.Rows.Count And total_unknown > 0 Then
                    'If total_unknown > 0 Then

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>N/A</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & totalPart_unknown & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format((totalAmt * totalPart_unknown), "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & (tpartno + totalPart_unknown) & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format(((tpartno + totalPart_unknown) * totalAmt), "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                ElseIf i = dtUser.Rows.Count - 1 Then

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & tpartno & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format((Reporttotal), "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                End If

                ' Else

                i = i + 1
                'End If


            Loop

        oWrite.WriteLine("</REPORT_DATA>")
        oWrite.WriteLine("<REPORT_FOOTER>")
        oWrite.WriteLine("<CONTACT_DETAILS>")
        oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
        oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
        oWrite.WriteLine("<EXTN>8504</EXTN>")
        oWrite.WriteLine("</CONTACT_DETAILS>")

        oWrite.WriteLine("</REPORT_FOOTER>")
        oWrite.WriteLine("</PENCOM_REPORT>")

        oWrite.Close()


            conn.Close()

            MFR551Updated()
            ' MFR551bb()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try




    End Sub
    Private Sub MFR550b()

        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim ClientAddy As String
        Dim empcode As String
        Dim totalPart_unknown As Integer = 0
        Dim tpartno As Integer = 0
        cmdUser.CommandTimeout = 1000
        cmdUser = conn.CreateCommand
        Try
            '''''good sql
            'sql = "select pkiclientid as pkiClientid,employer_name as employer_name,employer_code as employer_code, address as address from mfr550 where employer_code in ('PR000063198')"


            'sql = "select pkiclientid as pkiClientid,employer_name as employer_name,employer_code as employer_code from mfr550 where employer_code in ('PR0000026110')"


            sql = "select pkilcientid as pkiClientid,employer_name as employer_name,employer_code as employer_code from mfr550 where employer_code not in ('PR0000724744','PR0000023079','PR0000038328','PR0000023336','LWFIRM000556','PRSCH0001176','LWFIRM000040','PRSCH0001909','LWFIRM000156','PRSCH0001177','PRSCH0001724','PR0002008607','PR0000024210','PR0000051954','PR0000627541','PRSCH0002554','PU000044B012','PR0000288974','PR0000020439','PR0002002768','PR0000343148','PU000020F013','PRHOSP000297','UNIONS001280','PR0000193497','PR0000012356','PR0000615022','PRSCH0002702','PR0000056527','PU000043A004','PR0000066366','PRSCH0001784','PR0000023264','PR0002000984','PU000036F004','LWFIRM000132','UNIONS001629','PR0000637579','PR0000034866','PR0000013455','PR0000642134','LWFIRM000041','PR0000017075','PRSCH0001543','PR0000025817','LWFIRM000040','UNIONS000420','PR0000653457','PR0000642885','PR0000616096','PR0000621179','PU000038A001','STNGMIN00013','PU000063B012','PR0000657744','STOGSCH00016','PR0000092709','PR0000667768','PR0000041096','PR0000046188','STOGSCH00717','STKDSCH00001','PRSCH0000731','PR0000008206','PR0000222373','PR0000030522','PR0000068802','PR0000015620','PR0000071487','PR0000021570','PR0000064021','UNIONS000159','PR0000117656','PR0000073396','PR0000019454','PR0000470961','PU000036C015','PU000036C019','PU000036C017','PU000036C020','PU000032E007','PRSCH0000186','PR0002000136','PRSCH0000785','PU000025B012','PU000036C019','PU000036C017','PU000036C020','PU000032E007') order by employer_name"




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr550")
            dtUser = dsUser.Tables("mfr550")
            Dim unknown_partname As New ArrayList
            Dim unknown_partpin As New ArrayList
            Dim m As Integer = 0
            Dim total_unknown As Integer = 0
            totalClient_unknown.Clear()
            Do While j < dtUser.Rows.Count

                empcode = dtUser.Rows(j).Item("employer_code")
                '''''code before 2013-11-08 changes'''''''
                'If empcode.Length < 7 Then
                '    total_unknown = total_unknown + 1
                '    getPartInfoBackup(dtUser.Rows(j).Item("pkiClientid"))
                '    If partName.Count > 0 Then
                '        Do While m < partName.Count
                '            unknown_partname.Add(partName.Item(m))
                '            unknown_partpin.Add(partPIN.Item(m))
                '            m = m + 1
                '        Loop
                '    Else
                '    End If
                'Else

                totalpartno = getEnrollStatus(dtUser.Rows(j).Item("pkiClientid"))
                ' Reporttotal = Reporttotal + (CDbl(totalpartno) * totalAmt)

                getPartInfoBackupAdd(dtUser.Rows(j).Item("pkiClientid"))
                Dim z As Integer = 0
                Do While z < partExpectedCont.Count
                    Reporttotal = Reporttotal + partExpectedCont.Item(z)
                    z = z + 1
                Loop


                'End If
                j = j + 1
            Loop
            unknown_partname.TrimToSize()

            'totalClient_unknown.TrimToSize()
            j = 0

            'Do While j < totalClient_unknown.Count
            '    totalPart_unknown = totalPart_unknown + getEnrollStatus(totalClient_unknown.Item(j))
            '    j = j + 1
            'Loop
            ' getPartInfoBackup1(totalClient_unknown)
            'totalPart_unknown = unknown_partname.Count


            Reporttotal = Reporttotal + (totalPart_unknown * totalAmt)

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR550.xml")

            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_039.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>" & "MFR550" & "</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>" & "RETURN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")
            Do While i < dtUser.Rows.Count
                clientInfo = getClientInfo(dtUser.Rows(i).Item("pkiClientid"))


                ' MsgBox("" & dtUser.Rows(i).Item("pkiClientid"))

                partno = getEnrollStatus(dtUser.Rows(i).Item("pkiClientid"))
                If partno > 0 Then
                    totalpartno = totalpartno + partno
                    'ClientAddy = clientInfo.Item(3)
                    ' '' ''ClientAddy = dtUser.Rows(i).Item("address").ToString
                    ' '' ''If ClientAddy = "" Then
                    ' '' ''    ClientAddy = "N/A"
                    ' '' ''Else
                    ' '' ''    ClientAddy = ClientAddy.Replace("'", "")
                    ' '' ''End If



                    getPartInfoBackup(dtUser.Rows(i).Item("pkiClientid"))
                    getPartInfoBackupAdd(dtUser.Rows(i).Item("pkiClientid"))

                    Dim z As Integer = 0, totalExpected As Double = 0

                    Do While z < partExpectedCont.Count
                        totalExpected = totalExpected + partExpectedCont.Item(z)
                        z = z + 1
                    Loop


                    If partPostalAddress.Count = 0 Then
                        ClientAddy = "N/A"
                    Else
                        ClientAddy = partPostalAddress.Item(0)
                        ClientAddy = ClientAddy.Replace("'", "")
                        ClientAddy = ClientAddy.Replace("&", "/")
                    End If




                    Dim empName As String = ""
                    empName = dtUser.Rows(i).Item("employer_name")
                    empName = empName.Replace("&", "&amp;")
                    empcode = dtUser.Rows(i).Item("employer_code")

                    If empcode.Length > 6 Then






                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYER_CODE>" & empcode & "</EMPLOYER_CODE>")
                        oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                        oWrite.WriteLine("<EMPLOYER_ADDRESS>" & ClientAddy & "</EMPLOYER_ADDRESS>")
                        oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & partno & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                        '   oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format(partno * totalAmt, "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")

                        oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format(totalExpected, "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")

                        oWrite.WriteLine("</ITEMS_DATA>")
                        i = i + 1
                        sn = sn + 1
                        tpartno = tpartno + partno
                    Else
                        i = i + 1
                    End If



                    'total_unknown

                    If i = dtUser.Rows.Count And total_unknown > 0 Then
                        'If total_unknown > 0 Then

                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                        oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                        oWrite.WriteLine("<EMPLOYER_ADDRESS>N/A</EMPLOYER_ADDRESS>")
                        oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & totalPart_unknown & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                        oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format((totalAmt * totalPart_unknown), "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                        oWrite.WriteLine("</ITEMS_DATA>")

                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                        oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                        oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                        oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & (tpartno + totalPart_unknown) & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                        oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format(((tpartno + totalPart_unknown) * totalAmt), "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                    ElseIf i = dtUser.Rows.Count And total_unknown = 0 Then


                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                        oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                        oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                        oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & (tpartno + totalPart_unknown) & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                        oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format((Reporttotal), "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                    End If
                Else

                    i = i + 1
                End If
            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")

            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            conn.Close()
            MFR551bb()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub MFR550()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim ClientAddy As String
        Dim empcode As String
        Dim totalPart_unknown As Integer = 0
        Dim tpartno As Integer = 0

        cmdUser = conn.CreateCommand
        Try
            ' sql = "select distinct top 400 pkiClientid from Enpower_midas.dbo.tblclients where  pkiClientid not in (select employer_code from ContributionControl where month(ValueDate) = '" & Month(txtdate.Text) & "' and year(ValueDate) = '" & Year(txtdate.Text) & "' and employer_code is not null )"

            sql = "select distinct top 100 pkiClientid from Enpower_midas.dbo.tblclients where  pkiClientid not in (select employer_code from ContributionControl where employer_code is not null )"

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            Dim unknown_partname As New ArrayList
            Dim unknown_partpin As New ArrayList
            Dim m As Integer = 0
            totalClient_unknown.Clear()
            Do While j < dtUser.Rows.Count
                clientInfo = getClientInfo(dtUser.Rows(j).Item("pkiClientid"))
                empcode = clientInfo.Item(2).ToString

                If empcode.Length < 7 Then

                    getPartInfoBackup(dtUser.Rows(j).Item("pkiClientid"))
                    If partName.Count > 0 Then
                        Do While m < partName.Count
                            unknown_partname.Add(partName.Item(m))
                            unknown_partpin.Add(partPIN.Item(m))
                            m = m + 1
                        Loop
                    Else
                    End If
                Else
                    totalpartno = getEnrollStatus(dtUser.Rows(j).Item("pkiClientid"))
                    Reporttotal = Reporttotal + (CDbl(totalpartno) * totalAmt)
                End If
                j = j + 1
            Loop
            unknown_partname.TrimToSize()

            totalClient_unknown.TrimToSize()
            j = 0

            'Do While j < totalClient_unknown.Count
            '    totalPart_unknown = totalPart_unknown + getEnrollStatus(totalClient_unknown.Item(j))
            '    j = j + 1
            'Loop
            getPartInfoBackup1(totalClient_unknown)
            totalPart_unknown = unknown_partname.Count


            Reporttotal = Reporttotal + (totalPart_unknown * totalAmt)

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR550.xml")

            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_037"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>" & "MFR550" & "</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>" & "RETURN ON CONTRIBUTIONS RECEIVED" & "</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")
            Do While i < dtUser.Rows.Count
                clientInfo = getClientInfo(dtUser.Rows(i).Item("pkiClientid"))
                partno = getEnrollStatus(dtUser.Rows(i).Item("pkiClientid"))
                If partno > 0 Then
                    totalpartno = totalpartno + partno
                    ClientAddy = clientInfo.Item(3)
                    If ClientAddy = "" Then
                        ClientAddy = "N/A"
                    Else
                        ClientAddy = ClientAddy.Replace("'", "")
                    End If
                    Dim empName As String = ""
                    empName = clientInfo.Item(0)
                    empName = empName.Replace("&", "/")
                    empcode = clientInfo.Item(2).ToString

                    If empcode.Length > 6 Then
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYER_CODE>" & clientInfo.Item(2) & "</EMPLOYER_CODE>")
                        oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                        oWrite.WriteLine("<EMPLOYER_ADDRESS>" & ClientAddy & "</EMPLOYER_ADDRESS>")
                        oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & partno & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                        oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format(partno * totalAmt, "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        i = i + 1
                        sn = sn + 1
                        tpartno = tpartno + partno
                    Else
                        i = i + 1
                    End If





                    If i = dtUser.Rows.Count Then


                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                        oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                        oWrite.WriteLine("<EMPLOYER_ADDRESS>N/A</EMPLOYER_ADDRESS>")
                        oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & totalPart_unknown & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                        oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format((totalAmt * totalPart_unknown), "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                        oWrite.WriteLine("</ITEMS_DATA>")

                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                        oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                        oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                        oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & (tpartno + totalPart_unknown) & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                        oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format(((tpartno + totalPart_unknown) * totalAmt), "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                    End If
                Else
                    If i = dtUser.Rows.Count - 1 Then
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                        oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                        oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                        oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & totalpartno & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                        oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                    End If
                    i = i + 1
                End If
            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")

            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            conn.Close()
            MFR551b()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub MFR501backup()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim empcode As String
        cmdUser = conn.CreateCommand
        Try
            sql = "select distinct top 5 employer_code, sum(LocalAmount) as totalAmount,sum(isnull(CSD_Part_No,0)) as totalPart from ContributionControl where  month(ValueDate) = '" & Month(txtdate.Text) & "' and year(ValueDate) = '" & Year(txtdate.Text) & "' and employer_code is not null and CSD_Part_No is not null group by employer_code order by employer_code"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR501.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_038.xsd"">")
            Dim unknown_partname As New ArrayList
            Dim unknown_partpin As New ArrayList
            Dim k As Integer = 0
            Dim total_unknown As Double
            Dim totalPart_unknown As Integer
            Dim unknownpartCont As Double
            Dim partCont As Double
            unknown_partname.Clear()
            unknown_partpin.Clear()
            Do While j < dtUser.Rows.Count
                clientInfo.Clear()
                clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                empcode = clientInfo.Item(2).ToString
                If empcode.Length < 7 Then
                    total_unknown = total_unknown + CDbl(dtUser.Rows(j).Item("totalAmount"))
                    totalPart_unknown = totalPart_unknown + CDbl(dtUser.Rows(j).Item("totalPart"))
                    'getPartInfo(dtUser.Rows(j).Item("employer_code"))
                    If partName.Count > 0 Then
                        Do While k < partName.Count
                            unknown_partname.Add(partName.Item(k))
                            unknown_partpin.Add(partPIN.Item(k))
                            k = k + 1
                        Loop
                    Else
                    End If
                Else
                End If
                j = j + 1
            Loop
            j = 0

            unknownpartCont = total_unknown / totalPart_unknown

            Do While j < dtUser.Rows.Count
                Dim i As Integer = 0
                sn = 1

                If getEnrollStatus(dtUser.Rows(j).Item("employer_code")) > 0 Then
                    clientInfo.Clear()
                    clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                    'Reporttotal = totalAmt * getEnrollStatus(dtUser.Rows(j).Item("employer_code"))
                    MsgBox("" & getEnrollStatus(dtUser.Rows(j).Item("employer_code")) & "  " & dtUser.Rows(j).Item("employer_code"))
                    Reporttotal = dtUser.Rows(j).Item("totalAmount")


                    partCont = dtUser.Rows(j).Item("totalAmount") / dtUser.Rows(j).Item("totalPart")


                    Dim empName As String = ""
                    empName = clientInfo.Item(0)
                    empName = empName.Replace("&", "/")

                    oWrite.WriteLine("<EMPLOYER_DATA>")
                    oWrite.WriteLine("<REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_CODE>" & "MFR501" & "</REPORT_CODE>")
                    oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTION RECEIVED" & "</REPORT_NAME>")
                    oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                    oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & clientInfo.Item(2) & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                    oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                    oWrite.WriteLine("</REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_DATA>")

                    ' getPartInfo(dtUser.Rows(j).Item("employer_code"))

                    Do While i < partName.Count

                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(i) & "</EMPLOYEE_NAME>")
                        If partPIN.Item(i) = "" Then
                            oWrite.WriteLine("<PIN_NUMBER>TEMP00000000</PIN_NUMBER>")
                        Else
                            oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(i) & "</PIN_NUMBER>")
                        End If
                        oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(partCont, "0##.00") & "</AMOUNT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        i = i + 1
                        sn = sn + 1

                        If i = partName.Count Then

                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        End If

                    Loop
                    j = j + 1

                Else
                    j = j + 1
                End If

            Loop

            If unknown_partname.Count > 0 Then

                oWrite.WriteLine("<EMPLOYER_DATA>")
                oWrite.WriteLine("<REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_CODE>" & "MFR501" & "</REPORT_CODE>")
                oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTION RECEIVED" & "</REPORT_NAME>")
                oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                oWrite.WriteLine("<PFA_NAME>Leadway Pensure PFA Limited</PFA_NAME>")
                oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(total_unknown, "0##.00") & "</TOTAL_AMOUNT>")
                oWrite.WriteLine("</REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_DATA>")

                k = 0

                If unknown_partname.Count > 1 Then
                    sn = 1
                    Do While k < unknown_partname.Count
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & unknown_partname.Item(k) & "</EMPLOYEE_NAME>")
                        If unknown_partpin.Item(k) = "" Then
                            oWrite.WriteLine("<PIN_NUMBER>TEMP00000000</PIN_NUMBER>")
                        Else
                            oWrite.WriteLine("<PIN_NUMBER>" & unknown_partpin.Item(k) & "</PIN_NUMBER>")
                        End If
                        oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(unknownpartCont, "0##.##") & "</AMOUNT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        sn = sn + 1
                        k = k + 1

                        If k = unknown_partname.Count Then
                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(total_unknown, "0##.##") & "</AMOUNT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        End If
                    Loop
                Else
                End If
            Else
            End If
            oWrite.WriteLine("</PENCOM_REPORT>")
            oWrite.Close()
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub MFR501b()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim empcode As String
        cmdUser = conn.CreateCommand
        cmdUser.CommandTimeout = 1000
        Try
            '''latest script'''''

            sql = "select distinct top 100 a.mClientid as employer_code, b.gross as totalAmount,b.partCount as totalPart, a.employer_code as txtsarsno, a.employer_name as clientname,b.address  from pencom_employer_codes_back a,  moneybook_fund.dbo.mfr500 b where a.mClientid = b.fkiclientid  and a.mClientid is not null and a.employer_code not in ('PU000038B001' ,'PU000036E002' ,'PU000036B005','PU000036B010','PR0000064296','PR0000058532','PR0000154477','PR0000246399','PR0000087352','PR0000001959','PR0000648453','PR0002001852','PR0000013067','LWFIRM000221','PR0000006394','PR0000001053','PR0000000935','PR0000092481','PR0000161070','PR0000050005','UNIONS000653','PR0000298055','PU000020D008','PR0002005374','PR0000045449','PR0000124136','PR0000008095','PR0000635344','PRSCH0000730','PU000032B007','PU000036F002','PR0000324899','PU000045A001','PU000044A001','PU000042A001','PU0000220001','PU000038A001','PU000052A002','PR0000631951','PR0000108076','PR0000000558','PRSCH0001996','PR0000110042','PR0000063377','PR0000613413','PRHOSP000327','PU000035B003','PR0000024211','PR0000196748','PU000032B007','PU0000600001','PR0000499348','PR0000203646','PR0000621717','PR0000600664','PR0000198901','PR0000636512','PR0000076075','PU0000230001','PR0000610329','PR0000639130','PRSCH0000303','PR0000020088','PR0000012108','PR0000003923','LWFIRM000128','PR0000088772','PR0000054523','PR0000050129','PR0000032706','PR0000017781','PR0000008831','PR0000038815','PR0000025817','PU000035B003','PU000036F002','PU000044A001','PU000045A001','PU0000600001','PU000020E005','PU0000230001','PR0000724744','PR0000023079','PR0000038328','PR0000023336','LWFIRM000556','PRSCH0001176','LWFIRM000040','PR0000024210','PR0000051954','PR0000627541','PRSCH0002554','PU000044B012','PR0000288974','PR0000020439','PR0002002768','PR0000343148','PU000020F013','PRHOSP000297','UNIONS001280','PR0000193497','PR0000012356','PR0000615022','PRSCH0002702','PR0000056527','PU000043A004','PR0000066366','PRSCH0001784','PR0000023264','PR0002000984','PU000036F004','LWFIRM000132','UNIONS001629','PR0000637579','PR0000034866','PR0000013455','PR0000642134','LWFIRM000041','PR0000017075','PRSCH0001543','PR0000025817','LWFIRM000040','PRSCH0001909','LWFIRM000156','PRSCH0001177','PRSCH0001724','PR0002008607','PR0000007415','PR0000000041','PR0000064280','PU000025B009','PR0000199327','PR0000003159',' PR000438666','PR0000691554','PR0000001654','PR0000609526','PR0000261272','PR000438666','PR0000067318','PRHOSP000461','PR0000430453','PRSCH0001980','PRHOSP000309','PR0000106734','PR0000012497','PRSCH0005119','PR0000638887','PU000035B002','PR0002003919','PR0000017148','PRSCH0002416','PR0000065744','PR0000062769','PR0000078320','PR0000665438','PR0000045623','PR0002002026','PR0000031909','PRTEMP001735','PR0000022435','STZAMIN00005','PU000035B009','STOGSCH00525','STOGSCH00524','PR0000015930','PR0000058192','STOGSCH00523','PR0000154103','PR0000053193','PR0000379701','STKDSCH00016','STKDSCH00064','STOGSCH00527','PR0000375558','PR0000269837','PR0000418197','PU000052B002','PR0000021950','PR0000002753','PR0000015780','PR0000242552','PR0000040590','STOGSCH00526','STOGSCH00522','STOGSCH00525','STOGSCH00524','PR0000015930','PR0000058192','STOGSCH00523','PR0000154103','PR0000053193','PR0000379701','STKDSCH00016','STKDSCH00064','STOGSCH00527','PR0000375558','PR0000269837','PR0000418197','PU000052B002','PR0000021950','STLALGA00003','STOSSCH00652','PR0000001161','PR0000002143','PR0000049490','PR0000009632','PR0000021486','PR0000629040','PR0000019730','STLAPAR00049','PR0000006565','PR0000219533','PR0000455536','PR0000162306','PR0000616802','PR0000631990','PR0000134615','PR0000117656','PR0000308454','PRBNK0000014','PRBNK0000082','PRBNK0000084','PR0000009072','PR0000003315','PR0000007139','PR0000439916','PR0000029060','PR0000090804','PR0000113254','STLALGA00002','PU000032B012','PR0000073396','PR0000030522','PR0000340904','PR0000022949','PU000025B014','PU000025C003','PU000025C001','PRSCH0000091','PU000036C004','PU000036C010','PU000036B003','PU000036B003','PU000036C023','PU000036C012','PU000036C013','PU000036C016','PU000036C005','PU000036C003','PU000036C014','PU000032E002','PU000032E015','PU000032E003','PU000032E004','PU000032E014','PU000032E006','PU000032E007','PU000032E016','PU000032E013','PU000032E010','PU000036G007','PU000025C009','PU000025C005','PU000041C010','PU000032D031','PU000041C005','PU000036B008','PR0002000136','PU000036B002','PU000025B006','PU000025B001','PU000036C024','PU000025B007','PU000025B013','PU000025B004','PU000036E003','PU000036E001','PU000025B003','PU000025B002','PU000036F035','PU000025B015','PU000036B006','PU000036D007','PU000036D008','PU000036D003','PU000036D002','PU000036D006','PU000041C008','PU000036B001','PU000036B004','PR0000004119','PRSCH0000352','PR0000329902','PR0000052687','PR0000814573','PR0000015620','PR0000064021','PU000036C019','PU000036C017','PR0000023759' ,'PRSCH0001016','PR0000785435','PR0000437419','STOGSCH00016','PR0000092709','PR0000005765','PRSCH0000731','PR0000199528','STKDPAR00023','PRSCH0000785','PU000025B012','PRHOSP000304','PR0000472862') and partcount > 0 order by clientname "




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr500")
            dtUser = dsUser.Tables("mfr500")

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR501.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_038.xsd"">")
            Dim unknown_partname As New ArrayList
            Dim unknown_partpin As New ArrayList
            Dim unknown_partAmt As New ArrayList
            Dim k As Integer = 0
            Dim total_unknown As Double
            Dim totalPart_unknown As Integer
            ' Dim unknownpartCont As Double
            'Dim partCont As Double
            unknown_partname.Clear()
            unknown_partpin.Clear()
            Do While j < dtUser.Rows.Count
                clientInfo.Clear()
                clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                'empcode = clientInfo.Item(2).ToString
                empcode = dtUser.Rows(j).Item("txtsarsno").ToString
                'dtUser.Rows(j).Item("employer_code")
                If empcode.Length < 7 Then
                    total_unknown = total_unknown + CDbl(dtUser.Rows(j).Item("totalAmount"))
                    totalPart_unknown = totalPart_unknown + CDbl(dtUser.Rows(j).Item("totalPart"))
                    getPartInfo1(dtUser.Rows(j).Item("employer_code"))
                    If partName.Count > 0 Then
                        k = 0
                        Do While k < partName.Count
                            unknown_partname.Add(partName.Item(k))
                            unknown_partpin.Add(partPIN.Item(k))
                            unknown_partAmt.Add(partAmount.Item(k))
                            k = k + 1
                        Loop
                    Else
                    End If
                Else
                End If
                j = j + 1
            Loop
            j = 0

            '    unknownpartCont = total_unknown / totalPart_unknown

            Do While j < dtUser.Rows.Count
                Dim i As Integer = 0
                empcode = ""
                clientInfo.Clear()
                clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                empcode = dtUser.Rows(j).Item("txtsarsno").ToString
                sn = 1
                '  MsgBox("" & getEnrollStatus(dtUser.Rows(j).Item("employer_code")))
                If getEnrollStatus(dtUser.Rows(j).Item("employer_code")) > 0 And empcode.Length > 6 Then
                    'clientInfo.Clear()
                    'clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                    'Reporttotal = totalAmt * getEnrollStatus(dtUser.Rows(j).Item("employer_code"))
                    'MsgBox("" & getEnrollStatus(dtUser.Rows(j).Item("employer_code")) & "  " & dtUser.Rows(j).Item("employer_code"))
                    Reporttotal = dtUser.Rows(j).Item("totalAmount")


                    '  partCont = dtUser.Rows(j).Item("totalAmount") / dtUser.Rows(j).Item("totalPart")


                    Dim empName As String = ""

                    empName = dtUser.Rows(j).Item("clientname").ToString
                    empName = empName.Replace("&", "&amp;")

                    oWrite.WriteLine("<EMPLOYER_DATA>")
                    oWrite.WriteLine("<REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_CODE>" & "MFR501" & "</REPORT_CODE>")
                    oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTION RECEIVED" & "</REPORT_NAME>")
                    oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                    oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & dtUser.Rows(j).Item("txtsarsno") & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                    oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                    oWrite.WriteLine("</REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_DATA>")

                    '        getPartInfo(dtUser.Rows(j).Item("employer_code"))
                    getPartInfo1(dtUser.Rows(j).Item("employer_code"))

                    Do While i < partName.Count

                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(i) & "</EMPLOYEE_NAME>")
                        If partPIN.Item(i) = "" Then
                            oWrite.WriteLine("<PIN_NUMBER>TEMP00000000</PIN_NUMBER>")
                        Else
                            oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(i) & "</PIN_NUMBER>")
                        End If
                        oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(partAmount.Item(i), "0##.00") & "</AMOUNT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        i = i + 1
                        sn = sn + 1

                        If i = partName.Count Then

                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        End If

                    Loop
                    j = j + 1

                Else
                    j = j + 1
                End If

            Loop

            If unknown_partname.Count > 0 Then

                oWrite.WriteLine("<EMPLOYER_DATA>")
                oWrite.WriteLine("<REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_CODE>" & "MFR501" & "</REPORT_CODE>")
                oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTION RECEIVED" & "</REPORT_NAME>")
                oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                oWrite.WriteLine("<PFA_NAME>Leadway Pensure PFA Limited</PFA_NAME>")
                oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(total_unknown, "0##.00") & "</TOTAL_AMOUNT>")
                oWrite.WriteLine("</REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_DATA>")

                k = 0

                If unknown_partname.Count > 0 Then
                    sn = 1
                    Do While k < unknown_partname.Count
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & unknown_partname.Item(k) & "</EMPLOYEE_NAME>")
                        If unknown_partpin.Item(k) = "" Then
                            oWrite.WriteLine("<PIN_NUMBER>TEMP00000000</PIN_NUMBER>")
                        Else
                            oWrite.WriteLine("<PIN_NUMBER>" & unknown_partpin.Item(k) & "</PIN_NUMBER>")
                        End If
                        oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(unknown_partAmt.Item(k), "0##.##") & "</AMOUNT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        sn = sn + 1
                        k = k + 1

                        If k = unknown_partname.Count Then
                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(total_unknown, "0##.##") & "</AMOUNT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        End If
                    Loop
                Else
                End If
            Else
            End If
            oWrite.WriteLine("</PENCOM_REPORT>")
            oWrite.Close()


            conn.Close()
            '     MFR550b()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub
    Private Sub MFR501()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim empcode As String
        cmdUser = conn.CreateCommand
        Try
            sql = "select top 5 fkiclientid as employer_code, gross as totalAmount,partCount as totalPart from mfr500 where fkiclientid is not null order by txtclientname"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr500")
            dtUser = dsUser.Tables("mfr500")

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR501.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_038.xsd"">")
            Dim unknown_partname As New ArrayList
            Dim unknown_partpin As New ArrayList
            Dim unknown_partAmt As New ArrayList
            Dim k As Integer = 0
            Dim total_unknown As Double
            Dim totalPart_unknown As Integer
            ' Dim unknownpartCont As Double
            'Dim partCont As Double
            unknown_partname.Clear()
            unknown_partpin.Clear()
            Do While j < dtUser.Rows.Count
                clientInfo.Clear()
                clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                empcode = clientInfo.Item(2).ToString
                If empcode.Length < 7 Then
                    total_unknown = total_unknown + CDbl(dtUser.Rows(j).Item("totalAmount"))
                    totalPart_unknown = totalPart_unknown + CDbl(dtUser.Rows(j).Item("totalPart"))
                    'getPartInfo(dtUser.Rows(j).Item("employer_code"), dtUser.Rows(j).Item("UniqueID"))
                    getPartInfo1(dtUser.Rows(j).Item("employer_code"))
                    If partName.Count > 0 Then
                        k = 0
                        Do While k < partName.Count
                            unknown_partname.Add(partName.Item(k))
                            unknown_partpin.Add(partPIN.Item(k))
                            unknown_partAmt.Add(partAmount.Item(k))
                            k = k + 1
                        Loop
                    Else
                    End If
                Else
                End If
                j = j + 1
            Loop
            j = 0

            '    unknownpartCont = total_unknown / totalPart_unknown

            Do While j < dtUser.Rows.Count
                Dim i As Integer = 0
                sn = 1
                empcode = ""
                clientInfo.Clear()
                clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                empcode = clientInfo.Item(2).ToString

                If getEnrollStatus(dtUser.Rows(j).Item("employer_code")) > 0 And empcode.Length > 6 Then
                    clientInfo.Clear()
                    clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                    'Reporttotal = totalAmt * getEnrollStatus(dtUser.Rows(j).Item("employer_code"))
                    'MsgBox("" & getEnrollStatus(dtUser.Rows(j).Item("employer_code")) & "  " & dtUser.Rows(j).Item("employer_code"))
                    Reporttotal = dtUser.Rows(j).Item("totalAmount")


                    '  partCont = dtUser.Rows(j).Item("totalAmount") / dtUser.Rows(j).Item("totalPart")


                    Dim empName As String = ""
                    empName = clientInfo.Item(0)
                    empName = empName.Replace("&", "/")

                    oWrite.WriteLine("<EMPLOYER_DATA>")
                    oWrite.WriteLine("<REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_CODE>" & "MFR501" & "</REPORT_CODE>")
                    oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTION RECEIVED" & "</REPORT_NAME>")
                    oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                    oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & clientInfo.Item(2) & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                    oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                    oWrite.WriteLine("</REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_DATA>")

                    '        getPartInfo(dtUser.Rows(j).Item("employer_code"))
                    '  getPartInfo(dtUser.Rows(j).Item("employer_code"), dtUser.Rows(j).Item("UniqueID"))
                    getPartInfo1(dtUser.Rows(j).Item("employer_code"))
                    Do While i < partName.Count

                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(i) & "</EMPLOYEE_NAME>")
                        If partPIN.Item(i) = "" Then
                            oWrite.WriteLine("<PIN_NUMBER>TEMP00000000</PIN_NUMBER>")
                        Else
                            oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(i) & "</PIN_NUMBER>")
                        End If
                        oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(partAmount.Item(i), "0##.00") & "</AMOUNT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        i = i + 1
                        sn = sn + 1

                        If i = partName.Count Then

                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        End If

                    Loop
                    j = j + 1

                Else
                    j = j + 1
                End If

            Loop

            If unknown_partname.Count > 0 Then

                oWrite.WriteLine("<EMPLOYER_DATA>")
                oWrite.WriteLine("<REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_CODE>" & "MFR501" & "</REPORT_CODE>")
                oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTION RECEIVED" & "</REPORT_NAME>")
                oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                oWrite.WriteLine("<PFA_NAME>Leadway Pensure PFA Limited</PFA_NAME>")
                oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(total_unknown, "0##.00") & "</TOTAL_AMOUNT>")
                oWrite.WriteLine("</REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_DATA>")

                k = 0

                If unknown_partname.Count > 1 Then
                    sn = 1
                    Do While k < unknown_partname.Count
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & unknown_partname.Item(k) & "</EMPLOYEE_NAME>")
                        If unknown_partpin.Item(k) = "" Then
                            oWrite.WriteLine("<PIN_NUMBER>TEMP00000000</PIN_NUMBER>")
                        Else
                            oWrite.WriteLine("<PIN_NUMBER>" & unknown_partpin.Item(k) & "</PIN_NUMBER>")
                        End If
                        oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(unknown_partAmt.Item(k), "0##.##") & "</AMOUNT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        sn = sn + 1
                        k = k + 1

                        If k = unknown_partname.Count Then
                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_RECEIVED>" & Format(total_unknown, "0##.##") & "</AMOUNT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        End If
                    Loop
                Else
                End If


            Else

            End If

            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            conn.Close()
            MFR550()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub

    Private Sub MFR551b()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim empcode As String
        Dim unknown_partname As New ArrayList
        Dim unknown_partpin As New ArrayList
        cmdUser = conn.CreateCommand
        Try

            sql = "select distinct top 100 pkiClientid from Enpower_midas.dbo.tblclients where  pkiClientid not in (select employer_code from ContributionControl where employer_code is not null)"

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            Dim i As Integer = 0, k As Integer = 0, m As Integer = 0
            oWrite = File.CreateText("C:\MFR551.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_040"">")
            unknown_partname.Clear()
            unknown_partpin.Clear()
            Do While k < dtUser.Rows.Count
                clientInfo = getClientInfo(dtUser.Rows(k).Item("pkiClientid"))
                empcode = clientInfo.Item(2).ToString
                If empcode.Length < 7 Then
                    getPartInfoBackup(dtUser.Rows(k).Item("pkiClientid"))
                    totalClient_unknown.Add(dtUser.Rows(k).Item("pkiClientid"))
                    If partName.Count > 0 Then
                        Do While m < partName.Count
                            unknown_partname.Add(partName.Item(m))
                            unknown_partpin.Add(partPIN.Item(m))
                            m = m + 1
                        Loop
                    Else
                    End If
                Else
                End If
                k = k + 1
            Loop
            Do While j < dtUser.Rows.Count
                totalClient_unknown.Clear()




                totalClient_unknown.TrimToSize()
                clientInfo.Clear()
                empcode = ""
                clientInfo = getClientInfo(dtUser.Rows(j).Item("pkiClientid"))
                empcode = clientInfo.Item(2).ToString
                sn = 1
                If getEnrollStatus(dtUser.Rows(j).Item("pkiClientid")) > 0 And empcode.Length > 6 Then


                    ' clientInfo = getClientInfo(dtUser.Rows(j).Item("pkiClientid"))
                    Reporttotal = totalAmt * getEnrollStatus(dtUser.Rows(j).Item("pkiClientid"))
                    'empcode = clientInfo.Item(2).ToString
                    Dim empName As String = ""
                    empName = clientInfo.Item(0)
                    empName = empName.Replace("&", "/")
                    oWrite.WriteLine("<EMPLOYER_DATA>")
                    oWrite.WriteLine("<REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_CODE>" & "MFR551" & "</REPORT_CODE>")
                    oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
                    oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                    oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & clientInfo.Item(2) & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                    oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                    oWrite.WriteLine("</REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_DATA>")

                    Dim partnamesUNKNOWN As New ArrayList
                    Dim partPINUNKNOWN As New ArrayList
                    Dim a As Integer = 0
                    i = 0
                    getPartInfoBackup(dtUser.Rows(j).Item("pkiClientid"))


                    Do While i < partName.Count
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(i) & "</EMPLOYEE_NAME>")
                        oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(i) & "</PIN_NUMBER>")
                        oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(totalAmt, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        i = i + 1
                        sn = sn + 1
                        If i = partName.Count Then
                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        Else
                        End If
                    Loop
                    j = j + 1
                Else
                    j = j + 1
                End If



            Loop



            If unknown_partname.Count > 0 Then


                Reporttotal = totalAmt * unknown_partname.Count

                Dim L As Integer = 0
                oWrite.WriteLine("<EMPLOYER_DATA>")
                oWrite.WriteLine("<REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_CODE>" & "MFR551" & "</REPORT_CODE>")
                oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
                oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                oWrite.WriteLine("</REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_DATA>")
                sn = 1
                Do While L < unknown_partname.Count

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYEE_NAME>" & unknown_partname.Item(L) & "</EMPLOYEE_NAME>")
                    oWrite.WriteLine("<PIN_NUMBER>" & unknown_partpin.Item(L) & "</PIN_NUMBER>")
                    oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(totalAmt, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                    oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                    oWrite.WriteLine("</ITEMS_DATA>")
                    L = L + 1
                    sn = sn + 1
                    If L = unknown_partname.Count Then
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                        oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                        oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        oWrite.WriteLine("</REPORT_DATA>")
                        oWrite.WriteLine("<REPORT_FOOTER>")
                        oWrite.WriteLine("<CONTACT_DETAILS>")
                        oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                        oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                        oWrite.WriteLine("<EXTN>8504</EXTN>")
                        oWrite.WriteLine("</CONTACT_DETAILS>")
                        oWrite.WriteLine("</REPORT_FOOTER>")
                        oWrite.WriteLine("</EMPLOYER_DATA>")
                    End If

                Loop


            Else
            End If


            '''''''''''''''''''''''''''''''''''''''''''''''''''''

            ''''''''''''''''''''''''''

            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()
            conn.Close()

            MFR560()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub
    Private Sub MFR551Updated()


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser, dt551 As New DataTable
        Dim j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim empcode As String
        Dim unknown_partname As New ArrayList
        Dim unknown_partpin As New ArrayList
        cmdUser = conn.CreateCommand
        Try


            sql = "select top 100 distinct pkilcientid as pkiClientid,employer_name as employer_name,employer_code as employer_code,EmployerAddress,partCount,Amount from moneybook_fund.dbo.mfr550 where employer_code not in ('PR0000724744','PR0000023079','PR0000038328','PR0000023336','LWFIRM000556','PRSCH0001176','LWFIRM000040','PRSCH0001909','LWFIRM000156','PRSCH0001177','PRSCH0001724','PR0002008607','PR0000024210','PR0000051954','PR0000627541','PRSCH0002554','PU000044B012','PR0000288974','PR0000020439','PR0002002768','PR0000343148','PU000020F013','PRHOSP000297','UNIONS001280','PR0000193497','PR0000012356','PR0000615022','PRSCH0002702','PR0000056527','PU000043A004','PR0000066366','PRSCH0001784','PR0000023264','PR0002000984','PU000036F004','LWFIRM000132','UNIONS001629','PR0000637579','PR0000034866','PR0000013455','PR0000642134','LWFIRM000041','PR0000017075','PRSCH0001543','PR0000025817','LWFIRM000040','UNIONS000420','PR0000653457','PR0000642885','PR0000616096','PR0000621179','PU000038A001','STNGMIN00013','PU000063B012','PR0000657744','STOGSCH00016','PR0000092709','PR0000667768','PR0000041096','PR0000046188','STOGSCH00717','STKDSCH00001','PRSCH0000731','PR0000008206','PR0000222373','PR0000030522','PR0000068802','PR0000015620','PR0000071487','PR0000021570','PR0000064021','UNIONS000159','PR0000117656','PR0000073396','PR0000019454','PR0000470961','PU000036C015','PU000036C019','PU000036C017','PU000036C020','PU000032E007','PRSCH0000186','PR0002000136','PRSCH0000785','PU000025B012','PU000036C019','PU000036C017','PU000036C020','PU000032E007','PRSCH0000872','PRSCH0000348','PR0000387710','PU0000300015','PR0000691554','STKDSCH00016') order by employer_name"


            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr550")
            dtUser = dsUser.Tables("mfr550")

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR551.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_040.xsd"">")
            unknown_partname.Clear()
            unknown_partpin.Clear()
            Do While j < dtUser.Rows.Count
                Dim i As Integer = 0, k As Integer = 0, m As Integer = 0




                sn = 1
                dt551 = get551(dtUser.Rows(j).Item("pkiClientid"))
                Dim z As Integer = 0
                Reporttotal = 0
                Reporttotal = dt551.Rows.Count * 1000

                Dim empName As String = ""
                empcode = dtUser.Rows(j).Item("employer_code").ToString
                empName = dtUser.Rows(j).Item("employer_name").ToString
                empName = empName.Replace("&", "&amp;")
                oWrite.WriteLine("<EMPLOYER_DATA>")
                oWrite.WriteLine("<REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_CODE>" & "MFR551" & "</REPORT_CODE>")
                oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
                oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                oWrite.WriteLine("<EMPLOYER_CODE>" & empcode & "</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                oWrite.WriteLine("</REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_DATA>")

                Dim a As Integer = 0


                Do While i < dt551.Rows.Count

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYEE_NAME>" & dt551.Rows(i).Item("FullName") & "</EMPLOYEE_NAME>")
                    If dt551.Rows(i).Item("txtIDNo").ToString = "" Then
                        oWrite.WriteLine("<PIN_NUMBER>TEMP00000000</PIN_NUMBER>")
                    Else
                        oWrite.WriteLine("<PIN_NUMBER>" & dt551.Rows(i).Item("txtIDNo") & "</PIN_NUMBER>")
                    End If
                    Dim contAmt As Double = 0
                    contAmt = CDbl(dt551.Rows(i).Item("amount"))

                    oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(contAmt, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                    oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                    i = i + 1
                    sn = sn + 1
                    If i = dt551.Rows.Count Then
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                        oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                        oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        oWrite.WriteLine("</REPORT_DATA>")
                        oWrite.WriteLine("<REPORT_FOOTER>")
                        oWrite.WriteLine("<CONTACT_DETAILS>")
                        oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                        oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                        oWrite.WriteLine("<EXTN>8504</EXTN>")
                        oWrite.WriteLine("</CONTACT_DETAILS>")
                        oWrite.WriteLine("</REPORT_FOOTER>")
                        oWrite.WriteLine("</EMPLOYER_DATA>")
                    End If

                Loop
                j = j + 1

                ' Else
                ' j = j + 1
                'End If



            Loop


            'j = 0
            'sn = 1
            ''Do While j < totalClient_unknown.Count
            ''    If getEnrollStatus(totalClient_unknown.Item(j)) > 0 Then
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            'If unknown_partname.Count > 0 Then
            '    '''''''''''''''''''''''''''''''''''''''''''''''''''''
            '    ' ''clientInfo.Clear()
            '    ' ''clientInfo = getClientInfo(totalClient_unknown.Item(j))
            '    ' ''getPartInfoBackup1(totalClient_unknown)
            '    ' ''Reporttotal = totalAmt * partName.Count

            '    Reporttotal = totalAmt * unknown_partname.Count

            '    Dim L As Integer = 0
            '    oWrite.WriteLine("<EMPLOYER_DATA>")
            '    oWrite.WriteLine("<REPORT_HEADER>")
            '    oWrite.WriteLine("<REPORT_CODE>" & "MFR551" & "</REPORT_CODE>")
            '    oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
            '    oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            '    oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            '    oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
            '    oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
            '    oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            '    oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
            '    oWrite.WriteLine("</REPORT_HEADER>")
            '    oWrite.WriteLine("<REPORT_DATA>")
            '    Do While j < totalClient_unknown.Count

            '        If getEnrollStatus(totalClient_unknown.Item(j)) > 0 Then
            '            clientInfo.Clear()
            '            clientInfo = getClientInfo(totalClient_unknown.Item(j))


            '            ' getPartInfoBackup(totalClient_unknown.Item(j))

            '            getPartInfoBackup1(totalClient_unknown)
            '            Do While L < partName.Count
            '                oWrite.WriteLine("<ITEMS_DATA>")
            '                oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
            '                oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(L) & "</EMPLOYEE_NAME>")
            '                oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(L) & "</PIN_NUMBER>")
            '                'oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(totalAmt, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
            '                oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(partExpectedCont.Item(L), "0##.00") & "</AMOUNT_NOT_RECEIVED>")


            '                oWrite.WriteLine("<REMARKS>OK</REMARKS>")
            '                oWrite.WriteLine("</ITEMS_DATA>")
            '                L = L + 1
            '                sn = sn + 1
            '                If L = partName.Count Then
            '                    oWrite.WriteLine("<ITEMS_DATA>")
            '                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
            '                    oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
            '                    oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
            '                    oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
            '                    oWrite.WriteLine("<REMARKS>OK</REMARKS>")
            '                    oWrite.WriteLine("</ITEMS_DATA>")
            '                    oWrite.WriteLine("</REPORT_DATA>")
            '                    oWrite.WriteLine("<REPORT_FOOTER>")
            '                    oWrite.WriteLine("<CONTACT_DETAILS>")
            '                    oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            '                    oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            '                    oWrite.WriteLine("<EXTN>8504</EXTN>")
            '                    oWrite.WriteLine("</CONTACT_DETAILS>")
            '                    oWrite.WriteLine("</REPORT_FOOTER>")
            '                    oWrite.WriteLine("</EMPLOYER_DATA>")
            '                End If

            '            Loop
            '            j = j + 1

            '        Else
            '            j = j + 1
            '        End If



            '        j = j + 1
            '    Loop


            '    '''''''''''''''''''''''''''''''''''''''''''''''''''''
            'Else
            'End If
            '''''''''''''''''''''''''''

            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()
            conn.Close()

            ' MFR560()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub
    Private Sub MFR551bb()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim empcode As String
        Dim unknown_partname As New ArrayList
        Dim unknown_partpin As New ArrayList
        cmdUser = conn.CreateCommand
        Try


            sql = "select pkiclientid as pkiClientid,employer_name as employer_name,employer_code as employer_code from mfr550 where employer_code not in ('PR0000724744','PR0000023079','PR0000038328','PR0000023336','LWFIRM000556','PRSCH0001176','LWFIRM000040','PRSCH0001909','LWFIRM000156','PRSCH0001177','PRSCH0001724','PR0002008607','PR0000024210','PR0000051954','PR0000627541','PRSCH0002554','PU000044B012','PR0000288974','PR0000020439','PR0002002768','PR0000343148','PU000020F013','PRHOSP000297','UNIONS001280','PR0000193497','PR0000012356','PR0000615022','PRSCH0002702','PR0000056527','PU000043A004','PR0000066366','PRSCH0001784','PR0000023264','PR0002000984','PU000036F004','LWFIRM000132','UNIONS001629','PR0000637579','PR0000034866','PR0000013455','PR0000642134','LWFIRM000041','PR0000017075','PRSCH0001543','PR0000025817','LWFIRM000040','UNIONS000420','PR0000653457','PR0000642885','PR0000616096','PR0000621179','PU000038A001','STNGMIN00013','PU000063B012','PR0000657744','STOGSCH00016','PR0000092709','PR0000667768','PR0000041096','PR0000046188','STOGSCH00717','STKDSCH00001','PRSCH0000731','PR0000008206','PR0000222373','PR0000030522','PR0000068802','PR0000015620','PR0000071487','PR0000021570','PR0000064021','UNIONS000159','PR0000117656','PR0000073396','PR0000019454','PR0000470961','PU000036C015','PU000036C019','PU000036C017','PU000036C020','PU000032E007','PRSCH0000186','PR0002000136','PRSCH0000785','PU000025B012','PU000036C019','PU000036C017','PU000036C020','PU000032E007') order by employer_name"


            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr550")
            dtUser = dsUser.Tables("mfr550")

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR551.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_040.xsd"">")
            unknown_partname.Clear()
            unknown_partpin.Clear()
            Do While j < dtUser.Rows.Count
                Dim i As Integer = 0, k As Integer = 0, m As Integer = 0
                totalClient_unknown.Clear()
                '''''''''''''''''''''''''''''''''''''''''''''''
                ''''backup code be 2013-11-08 edit'''''''''''''
                '''''''''''''''''''''''''''''''''''''''''''''''
                'Do While k < dtUser.Rows.Count

                '    empcode = dtUser.Rows(k).Item("employer_code").ToString
                '    If empcode.Length < 7 Then
                '        getPartInfoBackup(dtUser.Rows(k).Item("pkiClientid"))
                '        totalClient_unknown.Add(dtUser.Rows(k).Item("pkiClientid"))

                '        If partName.Count > 0 Then
                '            Do While m < partName.Count
                '                unknown_partname.Add(partName.Item(m))
                '                unknown_partpin.Add(partPIN.Item(m))
                '                m = m + 1
                '            Loop
                '        Else
                '        End If

                '    Else
                '    End If
                '    k = k + 1
                'Loop
                ''''''''''''''''''''''''''''''''''''''''''''''''''''
                ''''''''''''''''''''''''''''''''''''''''''''''''''''

                totalClient_unknown.TrimToSize()
                empcode = ""

                empcode = dtUser.Rows(j).Item("employer_code").ToString



                sn = 1
                If getEnrollStatus(dtUser.Rows(j).Item("pkiClientid")) > 0 And empcode.Length > 6 Then

                    getPartInfoBackupAdd(dtUser.Rows(j).Item("pkiClientid"))

                    Dim z As Integer = 0
                    Reporttotal = 0
                    Do While z < partExpectedCont.Count

                        Reporttotal = Reporttotal + partExpectedCont.Item(z)
                        z = z + 1

                    Loop


                    Dim empName As String = ""
                    empName = dtUser.Rows(j).Item("employer_name").ToString
                    empName = empName.Replace("&", "&amp;")
                    oWrite.WriteLine("<EMPLOYER_DATA>")
                    oWrite.WriteLine("<REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_CODE>" & "MFR551" & "</REPORT_CODE>")
                    oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
                    oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                    oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & empcode & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                    oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                    oWrite.WriteLine("</REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_DATA>")

                    Dim partnamesUNKNOWN As New ArrayList
                    Dim partPINUNKNOWN As New ArrayList
                    Dim a As Integer = 0


                    ''partnamesUNKNOWN.Clear()
                    ''partPINUNKNOWN.Clear()
                    ''Do While a < totalClient_unknown.Count
                    ''    getPartInfoBackup(dtUser.Rows(j).Item("pkiClientid"))
                    ''Loop
                    '' '' '' ''getPartInfoBackupAdd(dtUser.Rows(j).Item("pkiClientid"))
                    Do While i < partName.Count
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(i) & "</EMPLOYEE_NAME>")
                        If partPIN.Item(i).ToString = "" Then
                            oWrite.WriteLine("<PIN_NUMBER>TEMP00000000</PIN_NUMBER>")
                        Else
                            oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(i) & "</PIN_NUMBER>")
                        End If
                        Dim contAmt As Double = 0
                        contAmt = CDbl(partExpectedCont.Item(i))

                        oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(contAmt, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        i = i + 1
                        sn = sn + 1
                        If i = partName.Count Then
                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        End If

                    Loop
                    j = j + 1

                Else
                    j = j + 1
                End If



            Loop
            j = 0
            sn = 1
            'Do While j < totalClient_unknown.Count
            '    If getEnrollStatus(totalClient_unknown.Item(j)) > 0 Then
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            If unknown_partname.Count > 0 Then
                '''''''''''''''''''''''''''''''''''''''''''''''''''''
                ' ''clientInfo.Clear()
                ' ''clientInfo = getClientInfo(totalClient_unknown.Item(j))
                ' ''getPartInfoBackup1(totalClient_unknown)
                ' ''Reporttotal = totalAmt * partName.Count

                Reporttotal = totalAmt * unknown_partname.Count

                Dim L As Integer = 0
                oWrite.WriteLine("<EMPLOYER_DATA>")
                oWrite.WriteLine("<REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_CODE>" & "MFR551" & "</REPORT_CODE>")
                oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
                oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                oWrite.WriteLine("</REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_DATA>")
                Do While j < totalClient_unknown.Count

                    If getEnrollStatus(totalClient_unknown.Item(j)) > 0 Then
                        clientInfo.Clear()
                        clientInfo = getClientInfo(totalClient_unknown.Item(j))


                        ' getPartInfoBackup(totalClient_unknown.Item(j))

                        getPartInfoBackup1(totalClient_unknown)
                        Do While L < partName.Count
                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(L) & "</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(L) & "</PIN_NUMBER>")
                            'oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(totalAmt, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                            oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(partExpectedCont.Item(L), "0##.00") & "</AMOUNT_NOT_RECEIVED>")


                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            L = L + 1
                            sn = sn + 1
                            If L = partName.Count Then
                                oWrite.WriteLine("<ITEMS_DATA>")
                                oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                                oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                                oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                                oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                                oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                                oWrite.WriteLine("</ITEMS_DATA>")
                                oWrite.WriteLine("</REPORT_DATA>")
                                oWrite.WriteLine("<REPORT_FOOTER>")
                                oWrite.WriteLine("<CONTACT_DETAILS>")
                                oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                                oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                                oWrite.WriteLine("<EXTN>8504</EXTN>")
                                oWrite.WriteLine("</CONTACT_DETAILS>")
                                oWrite.WriteLine("</REPORT_FOOTER>")
                                oWrite.WriteLine("</EMPLOYER_DATA>")
                            End If

                        Loop
                        j = j + 1

                    Else
                        j = j + 1
                    End If



                    j = j + 1
                Loop


                '''''''''''''''''''''''''''''''''''''''''''''''''''''
            Else
            End If
            ''''''''''''''''''''''''''

            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()
            conn.Close()

            ' MFR560()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub


    Private Sub MFR551()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim j As Integer = 0
        Dim sn As Integer = 1
        Dim partno As Integer = 0, totalpartno As Integer = 0
        Dim totalAmt As Double = 1000
        Dim Reporttotal As Double = 0
        Dim empcode As String
        Dim unknown_partname As New ArrayList
        Dim unknown_partpin As New ArrayList
        cmdUser = conn.CreateCommand
        Try
            'sql = "select distinct pkiClientid from Enpower_midas.dbo.tblclients where  pkiClientid not in (select employer_code from ContributionControl where month(ValueDate) = '" & Month(txtdate.Text) & "' and year(ValueDate) = '" & Year(txtdate.Text) & "' and employer_code is not null )"

            sql = "select distinct top 10 pkiClientid from Enpower_midas.dbo.tblclients where  pkiClientid not in (select employer_code from ContributionControl where employer_code is not null )"

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR551.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_040"">")
            unknown_partname.Clear()
            unknown_partpin.Clear()
            Do While j < dtUser.Rows.Count
                Dim i As Integer = 0, k As Integer = 0, m As Integer = 0
                totalClient_unknown.Clear()
                '''''''''''''''''''''''''''''''''''''''''''''''

                '''''''''''''''''''''''''''''''''''''''''''''''
                Do While k < dtUser.Rows.Count
                    'totalpartno = getEnrollStatus(dtUser.Rows(j).Item("pkiClientid"))
                    'Reporttotal = Reporttotal + (CDbl(totalpartno) * totalAmt)
                    clientInfo = getClientInfo(dtUser.Rows(k).Item("pkiClientid"))
                    empcode = clientInfo.Item(2).ToString

                    If empcode.Length < 7 Then
                        getPartInfoBackup(dtUser.Rows(k).Item("pkiClientid"))

                        totalClient_unknown.Add(dtUser.Rows(k).Item("pkiClientid"))

                        If partName.Count > 0 Then
                            Do While m < partName.Count
                                unknown_partname.Add(partName.Item(m))
                                unknown_partpin.Add(partPIN.Item(m))
                                m = m + 1
                            Loop
                        Else
                        End If

                    Else
                    End If
                    k = k + 1
                Loop
                ' unknown_partname.TrimToSize()
                ' unknown_partpin.TrimToSize()
                'MsgBox("" & unknown_partname.Count)


                totalClient_unknown.TrimToSize()
                clientInfo.Clear()
                empcode = ""
                clientInfo = getClientInfo(dtUser.Rows(j).Item("pkiClientid"))
                empcode = clientInfo.Item(2).ToString



                sn = 1
                If getEnrollStatus(dtUser.Rows(j).Item("pkiClientid")) > 0 And empcode.Length > 6 Then


                    ' clientInfo = getClientInfo(dtUser.Rows(j).Item("pkiClientid"))
                    Reporttotal = totalAmt * getEnrollStatus(dtUser.Rows(j).Item("pkiClientid"))
                    'empcode = clientInfo.Item(2).ToString
                    Dim empName As String = ""
                    empName = clientInfo.Item(0)
                    empName = empName.Replace("&", "/")
                    oWrite.WriteLine("<EMPLOYER_DATA>")
                    oWrite.WriteLine("<REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_CODE>" & "MFR551" & "</REPORT_CODE>")
                    oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
                    oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                    oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & clientInfo.Item(2) & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                    oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                    oWrite.WriteLine("</REPORT_HEADER>")
                    oWrite.WriteLine("<REPORT_DATA>")

                    Dim partnamesUNKNOWN As New ArrayList
                    Dim partPINUNKNOWN As New ArrayList
                    Dim a As Integer = 0
                    ''partnamesUNKNOWN.Clear()
                    ''partPINUNKNOWN.Clear()
                    ''Do While a < totalClient_unknown.Count

                    ''    getPartInfoBackup(dtUser.Rows(j).Item("pkiClientid"))


                    ''Loop

                    getPartInfoBackup(dtUser.Rows(j).Item("pkiClientid"))


                    Do While i < partName.Count
                        oWrite.WriteLine("<ITEMS_DATA>")
                        oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                        oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(i) & "</EMPLOYEE_NAME>")
                        oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(i) & "</PIN_NUMBER>")
                        oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(totalAmt, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                        oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                        oWrite.WriteLine("</ITEMS_DATA>")
                        i = i + 1
                        sn = sn + 1
                        If i = partName.Count Then
                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            oWrite.WriteLine("</REPORT_DATA>")
                            oWrite.WriteLine("<REPORT_FOOTER>")
                            oWrite.WriteLine("<CONTACT_DETAILS>")
                            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                            oWrite.WriteLine("<EXTN>8504</EXTN>")
                            oWrite.WriteLine("</CONTACT_DETAILS>")
                            oWrite.WriteLine("</REPORT_FOOTER>")
                            oWrite.WriteLine("</EMPLOYER_DATA>")
                        End If

                    Loop
                    j = j + 1

                Else
                    j = j + 1
                End If



            Loop
            j = 0
            sn = 1
            'Do While j < totalClient_unknown.Count
            '    If getEnrollStatus(totalClient_unknown.Item(j)) > 0 Then
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            If unknown_partname.Count > 0 Then
                '''''''''''''''''''''''''''''''''''''''''''''''''''''
                ' ''clientInfo.Clear()
                ' ''clientInfo = getClientInfo(totalClient_unknown.Item(j))
                ' ''getPartInfoBackup1(totalClient_unknown)
                ' ''Reporttotal = totalAmt * partName.Count

                Reporttotal = totalAmt * unknown_partname.Count

                Dim L As Integer = 0
                oWrite.WriteLine("<EMPLOYER_DATA>")
                oWrite.WriteLine("<REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_CODE>" & "MFR551" & "</REPORT_CODE>")
                oWrite.WriteLine("<REPORT_NAME>" & "BREAKDOWN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
                oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
                oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
                oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
                oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
                oWrite.WriteLine("</REPORT_HEADER>")
                oWrite.WriteLine("<REPORT_DATA>")
                Do While j < totalClient_unknown.Count

                    If getEnrollStatus(totalClient_unknown.Item(j)) > 0 Then
                        clientInfo.Clear()
                        clientInfo = getClientInfo(totalClient_unknown.Item(j))


                        ' getPartInfoBackup(totalClient_unknown.Item(j))

                        getPartInfoBackup1(totalClient_unknown)
                        Do While L < partName.Count
                            oWrite.WriteLine("<ITEMS_DATA>")
                            oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                            oWrite.WriteLine("<EMPLOYEE_NAME>" & partName.Item(L) & "</EMPLOYEE_NAME>")
                            oWrite.WriteLine("<PIN_NUMBER>" & partPIN.Item(L) & "</PIN_NUMBER>")
                            oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(totalAmt, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                            oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                            oWrite.WriteLine("</ITEMS_DATA>")
                            L = L + 1
                            sn = sn + 1
                            If L = partName.Count Then
                                oWrite.WriteLine("<ITEMS_DATA>")
                                oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                                oWrite.WriteLine("<EMPLOYEE_NAME>TOTAL</EMPLOYEE_NAME>")
                                oWrite.WriteLine("<PIN_NUMBER>TOTAL</PIN_NUMBER>")
                                oWrite.WriteLine("<AMOUNT_NOT_RECEIVED>" & Format(Reporttotal, "0##.00") & "</AMOUNT_NOT_RECEIVED>")
                                oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                                oWrite.WriteLine("</ITEMS_DATA>")
                                oWrite.WriteLine("</REPORT_DATA>")
                                oWrite.WriteLine("<REPORT_FOOTER>")
                                oWrite.WriteLine("<CONTACT_DETAILS>")
                                oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                                oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                                oWrite.WriteLine("<EXTN>8504</EXTN>")
                                oWrite.WriteLine("</CONTACT_DETAILS>")
                                oWrite.WriteLine("</REPORT_FOOTER>")
                                oWrite.WriteLine("</EMPLOYER_DATA>")
                            End If

                        Loop
                        j = j + 1

                    Else
                        j = j + 1
                    End If







                    j = j + 1
                Loop


                '''''''''''''''''''''''''''''''''''''''''''''''''''''
            Else
            End If
            ''''''''''''''''''''''''''

            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()
            conn.Close()

            MFR560()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub
    Private Sub MFR560()

        Dim sql As String = "", sqll As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim myComu As New SqlClient.SqlCommand
        Dim conts_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"

        conn.ConnectionString = conts_string

        conn.Open()
        myComu.CommandText = "delete from PreMFR560"
        myComu.CommandType = CommandType.Text
        myComu.Connection = conn
        myComu.ExecuteNonQuery()

        myComu.CommandText = "delete from MFR560"
        myComu.CommandType = CommandType.Text
        myComu.Connection = conn
        myComu.ExecuteNonQuery()

        Dim cmdUser, cmddUser As New SqlClient.SqlCommand
        Dim daUser, daaUser As New SqlClient.SqlDataAdapter
        Dim dsUser, dssUser As New DataSet
        Dim dtUser, dttUser As New DataTable
        Dim i As Integer = 0
        Dim empName As String
        Dim sn As Integer = 1, subplanID As String
        Dim balanced As Double = 0, processed As Double = 0, outstanding As Double = 0
        Dim lodgmentID As Integer
        Dim value_date As Date


        Try
            '  sql = "select distinct employer_code , sum(Balance) as balance,sum(Processed_Fund)as processed,sum(Oustanding) as outstanding from contributioncontrol where month(valuedate) = '11' and year(valuedate) = '2009' and RecStatus = 'C'and employer_code is not null group by employer_code"

            sql = "select distinct id_journaldetail,valuedate,employer_code , sum(Balance) as balance,sum(isnull(Processed_Fund,0))as processed,sum(isnull(Oustanding,0)) as outstanding from contributioncontrol where month(valuedate) = '09' and year(valuedate) = '2014' and recstatus ='C' and employer_code is not null and employer_code > 0 and employer_code <> '5872' group by id_journaldetail,valuedate,employer_code order by employer_code"

            'Month(txtdate.Value)

            clientInfo = New ArrayList
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            conn.Close()
            Do While i < dtUser.Rows.Count
                clientInfo.Clear()
                conn.Open()
                clientInfo = getClientInfo(dtUser.Rows(i).Item("employer_code"))
                subplanID = clientInfo.Item(5).ToString
                empName = clientInfo.Item(0)
                If empName.Length > 100 Then
                    empName = empName.Remove(100, empName.Length - 100)
                Else
                End If
                balanced = dtUser.Rows(i).Item("balance")
                processed = dtUser.Rows(i).Item("processed")
                outstanding = dtUser.Rows(i).Item("outstanding")
                empName = empName.Replace("'", "")
                lodgmentID = dtUser.Rows(i).Item("id_journaldetail")
                value_date = dtUser.Rows(i).Item("valuedate")


                myComu.CommandText = "INSERT INTO PreMFR560 (Subplan,Employer_Name,Balance_m,Processed_m,Outstanding_m,id_journaldetail,valuedate) values('" & subplanID & "','" & empName & "','" & balanced & "','" & processed & "','" & outstanding & "','" & lodgmentID & "','" & CDate(value_date).Date & "')"
                myComu.CommandType = CommandType.Text
                myComu.Connection = conn
                myComu.ExecuteNonQuery()

                i = i + 1

                conn.Close()

            Loop
            balanced = 0
            processed = 0
            outstanding = 0

            ' retrieving records for public

            sql = "SELECT SUM(Balance_m)as balance,sum(Processed_m)as processed, sum(Outstanding_m) as outstanding from premfr560 where substring(Subplan,1,1) in (3,4,5,6,7,8,9)"
            conn.Open()
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "premfr560")
            dtUser = dsUser.Tables("premfr560")
            balanced = dtUser.Rows(0).Item("balance")
            processed = dtUser.Rows(0).Item("processed")
            outstanding = dtUser.Rows(0).Item("outstanding")


            'inserting record for public...

            myComu.CommandText = "INSERT INTO MFR560 (Description,Cont_Recieved_M,Cont_Credited_M,Cont_UnCredited_M) values('PUBLIC SECTOR','" & balanced & "','" & processed & "','" & outstanding & "')"
            myComu.CommandType = CommandType.Text
            myComu.Connection = conn
            myComu.ExecuteNonQuery()


            ' retrieving records for private....

            sqll = "SELECT SUM(Balance_m)as balance,sum(Processed_m)as processed, sum(Outstanding_m) as outstanding from premfr560 where substring(Subplan,1,1) in (1,2)"
            cmddUser = conn.CreateCommand
            cmddUser.CommandText = sqll
            daaUser.SelectCommand = cmddUser
            daaUser.Fill(dssUser, "premfr560")
            dttUser = dssUser.Tables("premfr560")
            balanced = dttUser.Rows(0).Item("balance")
            processed = dttUser.Rows(0).Item("processed")
            outstanding = dttUser.Rows(0).Item("outstanding")


            ' inserting private sector info....

            myComu.CommandText = "INSERT INTO MFR560 (Description,Cont_Recieved_M,Cont_Credited_M,Cont_UnCredited_M) values('PRIVATE SECTOR','" & balanced & "','" & processed & "','" & outstanding & "')"
            myComu.CommandType = CommandType.Text
            myComu.Connection = conn
            myComu.ExecuteNonQuery()


            'clearing premfr560

            myComu.CommandText = "delete from premfr560"
            myComu.CommandType = CommandType.Text
            myComu.Connection = conn
            myComu.ExecuteNonQuery()
            conn.Close()



            cmddUser = New SqlClient.SqlCommand
            cmdUser = New SqlClient.SqlCommand
            daaUser = New SqlClient.SqlDataAdapter
            dssUser = New DataSet
            dttUser = New DataTable
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable


            sql = "select distinct  employer_code , sum(isnull(Balance,0)) as balance,sum(isnull(Processed_Fund,0))as processed,sum(isnull(Oustanding,0)) as outstanding from contributioncontrol where RecStatus = 'C'and valuedate < '2014-10-01' and employer_code is not null and employer_code > 0 and employer_code not in (7516,8033,10270,10458,11085,5872) group by employer_code order by employer_code"

            '  sql = "select distinct employer_code , sum(Balance) as balance,sum(Processed_Fund)as processed,sum(Oustanding) as outstanding from contributioncontrol where Month(valuedate) = 09 And  Year(valuedate) = 2009 and employer_code is not null group by employer_code"

            '   sql ="select * from contributioncontrol where recstatus = "C" order by valuedate"



            i = 0
            conn.Open()
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            '  conn.Close()
            Do While i < dtUser.Rows.Count
                clientInfo.Clear()
                '     conn.Open()

                clientInfo = getClientInfo(dtUser.Rows(i).Item("employer_code"))
                subplanID = clientInfo.Item(5).ToString
                empName = clientInfo.Item(0)
                If empName.Length > 100 Then
                    empName = empName.Remove(100, empName.Length - 100)
                Else
                End If
                balanced = dtUser.Rows(i).Item("balance")
                processed = dtUser.Rows(i).Item("processed")
                outstanding = dtUser.Rows(i).Item("outstanding")

                empName = empName.Replace("'", "")
                myComu.CommandText = "INSERT INTO PreMFR560 (Subplan,Employer_Name,Balance_m,Processed_m,Outstanding_m) values('" & subplanID & "','" & empName & "','" & balanced & "','" & processed & "','" & outstanding & "')"
                myComu.CommandType = CommandType.Text
                myComu.Connection = conn
                myComu.ExecuteNonQuery()

                i = i + 1

                '    conn.Close()

            Loop


            ' retrieving records for public

            sql = "SELECT SUM(Balance_m)as balance,sum(Processed_m)as processed, sum(Outstanding_m) as outstanding from premfr560 where subplan not like 'T%' and substring(Subplan,1,1) in (2,3,4,5,6,7,8,9)"
            'conn.Open()
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "premfr560")
            dtUser = dsUser.Tables("premfr560")
            balanced = dtUser.Rows(0).Item("balance")
            processed = dtUser.Rows(0).Item("processed")
            'outstanding = dtUser.Rows(0).Item("outstanding")
            Format(outstanding, "0##.00")
            outstanding = balanced - processed

            'update year to date record for public...

            myComu.CommandText = "update MFR560 set Cont_Recieved_YTD ='" & balanced & "',Cont_Credited_YTD='" & processed & "',Cont_UnCredited_YTD='" & Format(outstanding, "0##.00") & "' where Description ='PUBLIC SECTOR'"
            myComu.CommandType = CommandType.Text
            myComu.Connection = conn
            myComu.ExecuteNonQuery()


            'retrieving record for private....

            sqll = ""
            sqll = "SELECT SUM(Balance_m)as balance,sum(Processed_m)as processed, sum(Outstanding_m) as outstanding from premfr560 where subplan like '1%'"
            'substring(Subplan,1,1) in (1)"

            cmddUser = conn.CreateCommand
            cmddUser.CommandText = sqll
            daaUser.SelectCommand = cmddUser
            daaUser.Fill(dssUser, "premfr560")
            dttUser = dssUser.Tables("premfr560")
            balanced = dttUser.Rows(0).Item("balance")
            processed = dttUser.Rows(0).Item("processed")
            '  outstanding = dttUser.Rows(0).Item("outstanding")
            outstanding = balanced - processed

            'update year to date record for private....

            myComu.CommandText = "update MFR560 set Cont_Recieved_YTD ='" & balanced & "',Cont_Credited_YTD='" & processed & "',Cont_UnCredited_YTD='" & Format(outstanding, "0##.00") & "' where Description ='PRIVATE SECTOR'"
            myComu.CommandType = CommandType.Text
            myComu.Connection = conn
            myComu.ExecuteNonQuery()


            conn.Close()

            cmddUser = New SqlClient.SqlCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            Dim Reporttotal As Double = 0, totalMRecieved As Double = 0, totalMCredited As Double = 0, totalMUnCredited As Double = 0
            Dim totalYTDRecieved As Double = 0, totalYTDCredited As Double = 0, totalYTDUnCredited As Double = 0
            sql = ""
            sql = "select * from MFR560"
            i = 0
            conn.Open()

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "MFR560")
            dtUser = dsUser.Tables("MFR560")
            Do While i < dtUser.Rows.Count
                Reporttotal = Reporttotal + dtUser.Rows(i).Item("Cont_Credited_M")
                totalMRecieved = totalMRecieved + dtUser.Rows(i).Item("Cont_Recieved_M")
                'totalMCredited = totalMRecieved + dtUser.Rows(i).Item("Cont_Credited_M")
                totalMUnCredited = totalMUnCredited + dtUser.Rows(i).Item("Cont_UnCredited_M")

                totalYTDRecieved = totalYTDRecieved + dtUser.Rows(i).Item("Cont_Recieved_YTD")
                totalYTDCredited = totalYTDCredited + dtUser.Rows(i).Item("Cont_Credited_YTD")
                '   totalYTDUnCredited = totalYTDUnCredited + dtUser.Rows(i).Item("Cont_UnCredited_YTD")

                totalYTDUnCredited = totalYTDRecieved - totalYTDCredited



                i = i + 1
            Loop



            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR560.xml")

            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_041.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>" & "MFR560" & "</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>" & "RETURN ON CREDITING OF CONTRIBUTION RECEIVED" & "</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT_CREDITED>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT_CREDITED>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")
            i = 0
            Do While i < dtUser.Rows.Count




                oWrite.WriteLine("<ITEM_DATA>")
                oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                oWrite.WriteLine("<ITEM_DESCRIPTION>" & dtUser.Rows(i).Item("Description") & "</ITEM_DESCRIPTION>")
                'Format(dtUser.Rows(i).Item("Cont_UnCredited_YTD"), "0##.00")
                oWrite.WriteLine("<CONTRIBUTION_RECEIVED>" & Format(dtUser.Rows(i).Item("Cont_Recieved_M"), "0##.00") & "</CONTRIBUTION_RECEIVED>")
                oWrite.WriteLine("<CONTRIBUTION_CREDITED>" & Format(dtUser.Rows(i).Item("Cont_Credited_M"), "0##.00") & "</CONTRIBUTION_CREDITED>")
                oWrite.WriteLine("<CONTRIBUTION_NOT_CREDITED>" & Format(dtUser.Rows(i).Item("Cont_UnCredited_M"), "0##.00") & "</CONTRIBUTION_NOT_CREDITED>")
                oWrite.WriteLine("<YTD_CONTRIBUTION_RECEIVED>" & Format(dtUser.Rows(i).Item("Cont_Recieved_YTD"), "0##.00") & "</YTD_CONTRIBUTION_RECEIVED>")
                oWrite.WriteLine("<YTD_CONTRIBUTION_CREDITED>" & Format(dtUser.Rows(i).Item("Cont_Credited_YTD"), "0##.00") & "</YTD_CONTRIBUTION_CREDITED>")
                oWrite.WriteLine("<YTD_CONTRIBUTION_NOT_CREDITED>" & Format(dtUser.Rows(i).Item("Cont_UnCredited_YTD"), "0##.00") & "</YTD_CONTRIBUTION_NOT_CREDITED>")
                oWrite.WriteLine("</ITEM_DATA>")

                i = i + 1
                sn = sn + 1
                If i = dtUser.Rows.Count Then
                    oWrite.WriteLine("<ITEM_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<ITEM_DESCRIPTION>TOTAL</ITEM_DESCRIPTION>")
                    oWrite.WriteLine("<CONTRIBUTION_RECEIVED>" & Format(totalMRecieved, "0##.00") & "</CONTRIBUTION_RECEIVED>")
                    oWrite.WriteLine("<CONTRIBUTION_CREDITED>" & Format(Reporttotal, "0##.00") & "</CONTRIBUTION_CREDITED>")
                    oWrite.WriteLine("<CONTRIBUTION_NOT_CREDITED>" & Format(totalMUnCredited, "0##.00") & "</CONTRIBUTION_NOT_CREDITED>")
                    oWrite.WriteLine("<YTD_CONTRIBUTION_RECEIVED>" & Format(totalYTDRecieved, "0##.00") & "</YTD_CONTRIBUTION_RECEIVED>")
                    oWrite.WriteLine("<YTD_CONTRIBUTION_CREDITED>" & Format(totalYTDCredited, "0##.00") & "</YTD_CONTRIBUTION_CREDITED>")
                    oWrite.WriteLine("<YTD_CONTRIBUTION_NOT_CREDITED>" & Format(totalYTDUnCredited, "0##.00") & "</YTD_CONTRIBUTION_NOT_CREDITED>")

                    oWrite.WriteLine("</ITEM_DATA>")
                End If


            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")

            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()
            conn.Close()

            '  MFR600()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try




    End Sub
    Private Sub MFR500b()

        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs; Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer
        Dim sn As Integer = 1
        Dim clientInfo As New ArrayList
        Dim totalRecieved As Double = 0, totalPart As Double = 0, total_unknown As Double = 0, totalPart_unknown As Double
        Dim ClientAddy, empName, empcode As String
        empcode = ""

        cmdUser = conn.CreateCommand
        cmdUser.CommandTimeout = 1000

        Try
            '''latest script''''

            ' sql = "select distinct top 1 a.mClientid as employer_code, b.gross as totalAmount,b.partCount as totalPart, a.employer_code as txtsarsno, a.employer_name as clientname,b.address  from pencom_employer_codes_back a,  moneybook_fund.dbo.mfr500 b where a.mClientid = b.fkiclientid  and a.mClientid is not null and a.employer_code not in "

            sql = "select distinct top 100 a.mClientid as employer_code, b.gross as totalAmount,b.partCount as totalPart, a.employer_code as txtsarsno, a.employer_name as clientname,b.address  from pencom_employer_codes_back a,  moneybook_fund.dbo.mfr500 b where a.mClientid = b.fkiclientid  and a.mClientid is not null and a.employer_code not in ('PU000038B001' ,'PU000036E002' ,'PU000036B005','PU000036B010','PR0000064296','PR0000058532','PR0000154477','PR0000246399','PR0000087352','PR0000001959','PR0000648453','PR0002001852','PR0000013067','LWFIRM000221','PR0000006394','PR0000001053','PR0000000935','PR0000092481','PR0000161070','PR0000050005','UNIONS000653','PR0000298055','PU000020D008','PR0002005374','PR0000045449','PR0000124136','PR0000008095','PR0000635344','PRSCH0000730','PU000032B007','PU000036F002','PR0000324899','PU000045A001','PU000044A001','PU000042A001','PU0000220001','PU000038A001','PU000052A002','PR0000631951','PR0000108076','PR0000000558','PRSCH0001996','PR0000110042','PR0000063377','PR0000613413','PRHOSP000327','PU000035B003','PR0000024211','PR0000196748','PU000032B007','PU0000600001','PR0000499348','PR0000203646','PR0000621717','PR0000600664','PR0000198901','PR0000636512','PR0000076075','PU0000230001','PR0000610329','PR0000639130','PRSCH0000303','PR0000020088','PR0000012108','PR0000003923','LWFIRM000128','PR0000088772','PR0000054523','PR0000050129','PR0000032706','PR0000017781','PR0000008831','PR0000038815','PR0000025817','PU000035B003','PU000036F002','PU000044A001','PU000045A001','PU0000600001','PU000020E005','PU0000230001','PR0000724744','PR0000023079','PR0000038328','PR0000023336','LWFIRM000556','PRSCH0001176','LWFIRM000040','PR0000024210','PR0000051954','PR0000627541','PRSCH0002554','PU000044B012','PR0000288974','PR0000020439','PR0002002768','PR0000343148','PU000020F013','PRHOSP000297','UNIONS001280','PR0000193497','PR0000012356','PR0000615022','PRSCH0002702','PR0000056527','PU000043A004','PR0000066366','PRSCH0001784','PR0000023264','PR0002000984','PU000036F004','LWFIRM000132','UNIONS001629','PR0000637579','PR0000034866','PR0000013455','PR0000642134','LWFIRM000041','PR0000017075','PRSCH0001543','PR0000025817','LWFIRM000040','PRSCH0001909','LWFIRM000156','PRSCH0001177','PRSCH0001724','PR0002008607','PR0000007415','PR0000000041','PR0000064280','PU000025B009','PR0000199327','PR0000003159',' PR000438666','PR0000691554','PR0000001654','PR0000609526','PR0000261272','PR000438666','PR0000067318','PRHOSP000461','PR0000430453','PRSCH0001980','PRHOSP000309','PR0000106734','PR0000012497','PRSCH0005119','PR0000638887','PU000035B002','PR0002003919','PR0000017148','PRSCH0002416','PR0000065744','PR0000062769','PR0000078320','PR0000665438','PR0000045623','PR0002002026','PR0000031909','PRTEMP001735','PR0000022435','STZAMIN00005','PU000035B009','STOGSCH00525','STOGSCH00524','PR0000015930','PR0000058192','STOGSCH00523','PR0000154103','PR0000053193','PR0000379701','STKDSCH00016','STKDSCH00064','STOGSCH00527','PR0000375558','PR0000269837','PR0000418197','PU000052B002','PR0000021950','PR0000002753','PR0000015780','PR0000242552','PR0000040590','STOGSCH00526','STOGSCH00522','STOGSCH00525','STOGSCH00524','PR0000015930','PR0000058192','STOGSCH00523','PR0000154103','PR0000053193','PR0000379701','STKDSCH00016','STKDSCH00064','STOGSCH00527','PR0000375558','PR0000269837','PR0000418197','PU000052B002','PR0000021950','STLALGA00003','STOSSCH00652','PR0000001161','PR0000002143','PR0000049490','PR0000009632','PR0000021486','PR0000629040','PR0000019730','STLAPAR00049','PR0000006565','PR0000219533','PR0000455536','PR0000162306','PR0000616802','PR0000631990','PR0000134615','PR0000117656','PR0000308454','PRBNK0000014','PRBNK0000082','PRBNK0000084','PR0000009072','PR0000003315','PR0000007139','PR0000439916','PR0000029060','PR0000090804','PR0000113254','STLALGA00002','PU000032B012','PR0000073396','PR0000030522','PR0000340904','PR0000022949','PU000025B014','PU000025C003','PU000025C001','PRSCH0000091','PU000036C004','PU000036C010','PU000036B003','PU000036B003','PU000036C023','PU000036C012','PU000036C013','PU000036C016','PU000036C005','PU000036C003','PU000036C014','PU000032E002','PU000032E015','PU000032E003','PU000032E004','PU000032E014','PU000032E006','PU000032E007','PU000032E016','PU000032E013','PU000032E010','PU000036G007','PU000025C009','PU000025C005','PU000041C010','PU000032D031','PU000041C005','PU000036B008','PR0002000136','PU000036B002','PU000025B006','PU000025B001','PU000036C024','PU000025B007','PU000025B013','PU000025B004','PU000036E003','PU000036E001','PU000025B003','PU000025B002','PU000036F035','PU000025B015','PU000036B006','PU000036D007','PU000036D008','PU000036D003','PU000036D002','PU000036D006','PU000041C008','PU000036B001','PU000036B004','PR0000004119','PRSCH0000352','PR0000329902','PR0000052687','PR0000814573','PR0000015620','PR0000064021','PU000036C019','PU000036C017','PR0000023759' ,'PRSCH0001016','PR0000785435','PR0000437419','STOGSCH00016','PR0000092709','PR0000005765','PRSCH0000731','PR0000199528','STKDPAR00023','PRSCH0000785','PU000025B012','PRHOSP000304','PR0000472862') and partcount > 0 order by clientname "


            'PR000438666','PR0000691554','PR0000001654','PR0000609526','PR0000261272','PR000438666','PR0000067318','PRHOSP000461','PR0000430453','PRSCH0001980','PRHOSP000309','PR0000106734','PR0000012497','PRSCH0005119','PR0000638887','PU000035B002','PR0002003919','PR0000017148','PRSCH0002416',





            'sql = "select a.fkiclientid as employer_code, a.gross as totalAmount,a.partCount as totalPart,b.txtsarsno as txtsarsno, b.clientname as clientname,a.address as address from mfr500 a, mfr5000 b where txtaltclientname = clientname and txtaltclientname not like '%&%' and a.fkiclientid = b.fkiclientid "

            ''''good sql ''''


            '   sql = "select fkiclientid as employer_code, gross as totalAmount,partCount as totalPart,employer_code as txtsarsno, employer_name as clientname,address as address from mfr500 where employer_code not in ('PR0000064296','PR0000058532','PR0000154477','PR0000246399','PR0000087352','PR0000001959','PR0000648453','PR0002001852','PR0000013067','LWFIRM000221','PR0000006394','PR0000001053','PR0000000935','PR0000092481','PR0000161070','PR0000050005','UNIONS000653','PR0000298055','PU000020D008','PR0002005374','PR0000045449','PR0000124136','PR0000008095','PR0000635344','PRSCH0000730','PU000032B007','PU000036F002','PR0000324899','PU000045A001','PU000044A001','PU000042A001','PU0000220001','PU000038A001','PU000052A002','PR0000631951','PR0000108076','PR0000000558','PRSCH0001996','PR0000110042','PR0000063377','PR0000613413','PRHOSP000327','PU000035B003','PR0000024211','PR0000196748','PU000032B007','PU0000600001','PR0000499348','PR0000203646','PR0000621717','PR0000600664','PR0000198901','PR0000636512','PR0000076075','PU0000230001','PR0000610329','PR0000639130','PRSCH0000303','PR0000020088','PR0000012108','PR0000003923','LWFIRM000128','PR0000088772','PR0000054523','PR0000050129','PR0000032706','PR0000017781','PR0000008831','PR0000038815','PR0000025817') order by clientname "





            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr500")
            dtUser = dsUser.Tables("mfr500")

            Do While j < dtUser.Rows.Count
                totalRecieved = totalRecieved + CDbl(dtUser.Rows(j).Item("totalAmount"))
                totalPart = totalPart + CDbl(dtUser.Rows(j).Item("totalPart"))
                'clientInfo.Clear()
                'clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                'empcode = clientInfo.Item(2).ToString
                empcode = dtUser.Rows(j).Item("txtsarsno").ToString

                If empcode.Length < 7 Then
                    total_unknown = total_unknown + CDbl(dtUser.Rows(j).Item("totalAmount"))
                    totalPart_unknown = totalPart_unknown + CDbl(dtUser.Rows(j).Item("totalPart"))
                End If

                j = j + 1
            Loop




            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR500.xml")

            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_037.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>" & "MFR500" & "</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>" & "RETURN ON CONTRIBUTIONS RECEIVED" & "</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(totalRecieved, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")



            Do While i < dtUser.Rows.Count
                ' clientInfo.Clear()
                'clientInfo = getClientInfo(dtUser.Rows(i).Item("employer_code"))
                '  clientInfo = getClientInfo(6860)
                'ClientAddy = clientInfo.Item(3)
                getPartInfoBackup(dtUser.Rows(i).Item("employer_code"))
                '' '' ''ClientAddy = dtUser.Rows(i).Item("address").ToString
                '' '' ''If ClientAddy = "" Then
                '' '' ''    ClientAddy = "N/A"
                '' '' ''Else
                '' '' ''    ClientAddy = ClientAddy.Replace("'", "")
                '' '' ''    ClientAddy = ClientAddy.Replace("&", "/")
                '' '' ''End If
                ' MsgBox("" & partOfficeAddress.Count)

                If partPostalAddress.Count = 0 Then
                    ClientAddy = "N/A"
                Else
                    ClientAddy = partPostalAddress.Item(0)
                    ClientAddy = ClientAddy.Replace("'", "")
                    ClientAddy = ClientAddy.Replace("&", "/")
                End If
                '' '' ''If ClientAddy = "" Then
                '' '' ''    ClientAddy = "N/A"
                '' '' ''Else
                '' '' ''    ClientAddy = ClientAddy.Replace("'", "")
                '' '' ''    ClientAddy = ClientAddy.Replace("&", "/")
                '' '' ''End If

                empName = dtUser.Rows(i).Item("clientname")
                empName = empName.Replace("&", "&amp;")
                empcode = dtUser.Rows(i).Item("txtsarsno").ToString

                If empcode.Length > 6 Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & empcode & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>" & ClientAddy & "</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>" & dtUser.Rows(i).Item("totalPart") & "</NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_REMITTED_FOR_THE_MONTH>" & Format(dtUser.Rows(i).Item("totalAmount"), "0##.00") & "</AMOUNT_REMITTED_FOR_THE_MONTH>")



                    oWrite.WriteLine("</ITEMS_DATA>")
                    i = i + 1
                    sn = sn + 1
                Else
                    i = i + 1
                End If

                ' If totalPart_unknown = 0 Then
                If i = dtUser.Rows.Count And totalPart_unknown > 0 Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>N/A</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>" & totalPart_unknown & "</NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_REMITTED_FOR_THE_MONTH>" & Format(total_unknown, "0##.00") & "</AMOUNT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>" & totalPart & "</NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_REMITTED_FOR_THE_MONTH>" & Format(totalRecieved, "0##.00") & "</AMOUNT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")
                ElseIf i = dtUser.Rows.Count And totalPart_unknown = 0 Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>" & totalPart & "</NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_REMITTED_FOR_THE_MONTH>" & Format(totalRecieved, "0##.00") & "</AMOUNT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")
                End If
                '  Else
                'End If
            Loop
            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")

            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()

                 MFR501b()
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub
    Private Sub MFR500()

        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer
        Dim sn As Integer = 1
        Dim clientInfo As New ArrayList
        Dim totalRecieved As Double = 0, totalPart As Double = 0, total_unknown As Double = 0, totalPart_unknown As Double
        Dim ClientAddy, empName, empcode As String
        empcode = ""
        cmdUser = conn.CreateCommand
        Try
            sql = "select employer_code, LocalAmount as totalAmount,CSD_Part_No as totalPart from LogdementCSV where  month(ValueDate) = '" & Month(txtdate.Text) & "' and year(ValueDate) = '" & Year(txtdate.Text) & "' and uniqueid is not null"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "LogdementCSV")
            dtUser = dsUser.Tables("LogdementCSV")

            Do While j < dtUser.Rows.Count
                totalRecieved = totalRecieved + CDbl(dtUser.Rows(j).Item("totalAmount"))
                totalPart = totalPart + CDbl(dtUser.Rows(j).Item("totalPart"))
                clientInfo.Clear()
                clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                empcode = clientInfo.Item(2).ToString

                If empcode.Length < 7 Then
                    total_unknown = total_unknown + CDbl(dtUser.Rows(j).Item("totalAmount"))
                    totalPart_unknown = totalPart_unknown + CDbl(dtUser.Rows(j).Item("totalPart"))
                End If

                j = j + 1
            Loop




            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR500.xml")

            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_037"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>" & "MFR500" & "</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>" & "RETURN ON CONTRIBUTIONS RECEIVED" & "</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & totalRecieved & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                clientInfo.Clear()
                clientInfo = getClientInfo(dtUser.Rows(i).Item("employer_code"))
                '  clientInfo = getClientInfo(6860)


                ClientAddy = clientInfo.Item(3)
                If ClientAddy = "" Then
                    ClientAddy = "N/A"
                Else
                    ClientAddy = ClientAddy.Replace("'", "")
                    ClientAddy = ClientAddy.Replace("&", "/")
                End If

                empName = clientInfo.Item(0)
                empName = empName.Replace("&", "/")
                empcode = clientInfo.Item(2).ToString

                If empcode.Length > 6 Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & clientInfo.Item(2) & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>" & ClientAddy & "</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>" & dtUser.Rows(i).Item("totalPart") & "</NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_REMITTED_FOR_THE_MONTH>" & dtUser.Rows(i).Item("totalAmount") & "</AMOUNT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")
                    i = i + 1
                    sn = sn + 1
                Else
                    i = i + 1
                End If


                If i = dtUser.Rows.Count Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>N/A</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>" & totalPart_unknown & "</NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_REMITTED_FOR_THE_MONTH>" & total_unknown & "</AMOUNT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>" & totalPart & "</NO_OF_RSAS_WITH_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_REMITTED_FOR_THE_MONTH>" & totalRecieved & "</AMOUNT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")
                End If
            Loop
            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")

            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()

            MFR501()
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub
    Private Sub MFR500backup()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer
        Dim sn As Integer = 1
        Dim totalRecieved As Double = 0, totalPart As Double = 0, total_unknown As Double = 0, totalPart_unknown As Double
        Dim ClientAddy, empName, empcode As String
        empcode = ""
        cmdUser = conn.CreateCommand
        Try
            sql = "select * from re_mfr550 order by SERIAL_NO"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "re_mfr550")
            dtUser = dsUser.Tables("re_mfr550")
            Do While j < dtUser.Rows.Count
                totalRecieved = totalRecieved + CDbl(dtUser.Rows(j).Item("AMOUNT_NOT_REMITTED_FOR_THE_MONTH"))
                totalPart = totalPart + CDbl(dtUser.Rows(j).Item("NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH"))
                ' clientInfo.Clear()
                'clientInfo = getClientInfo(dtUser.Rows(j).Item("employer_code"))
                empcode = dtUser.Rows(i).Item("EMPLOYER_CODE")
                If empcode.Length < 7 Then
                    total_unknown = total_unknown + CDbl(dtUser.Rows(j).Item("AMOUNT_NOT_REMITTED_FOR_THE_MONTH"))
                    totalPart_unknown = totalPart_unknown + CDbl(dtUser.Rows(j).Item("NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH"))
                End If
                j = j + 1
            Loop




            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\MFR550.xml")

            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_037"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>" & "MFR550" & "</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>" & "RETURN ON CONTRIBUTIONS NOT RECEIVED" & "</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(totalRecieved, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                '  clientInfo.Clear()
                ' clientInfo = getClientInfo(dtUser.Rows(i).Item("employer_code"))
                '  clientInfo = getClientInfo(6860)


                ClientAddy = dtUser.Rows(i).Item("EMPLOYER_ADDRESS")
                '   If ClientAddy = "" Then
                'ClientAddy = "N/A"
                '  Else
                ClientAddy = ClientAddy.Replace("'", "")
                ClientAddy = ClientAddy.Replace("&", "/")
                ' End If

                '  empName = clientInfo.Item(0)
                'empName = empName.Replace("&", "/")
                empcode = dtUser.Rows(i).Item("EMPLOYER_CODE")
                If empcode.Length > 6 Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>" & dtUser.Rows(i).Item("EMPLOYER_CODE") & "</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>" & dtUser.Rows(i).Item("EMPLOYER_NAME") & "</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>" & ClientAddy & "</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & dtUser.Rows(i).Item("NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH") & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & dtUser.Rows(i).Item("AMOUNT_NOT_REMITTED_FOR_THE_MONTH") & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")
                    i = i + 1
                    sn = sn + 1
                Else
                    i = i + 1
                End If
                If i = dtUser.Rows.Count And totalPart_unknown > 0 Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>000000000000</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>UNKNOWN</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>N/A</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & totalPart_unknown & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & total_unknown & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & totalPart & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & totalRecieved & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")


                ElseIf i = dtUser.Rows.Count And totalPart_unknown = 0 Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<EMPLOYER_ADDRESS>TOTAL</EMPLOYER_ADDRESS>")
                    oWrite.WriteLine("<NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>" & totalPart & "</NO_OF_RSAS_WITHOUT_REMITTANCE_FOR_THE_MONTH>")
                    oWrite.WriteLine("<AMOUNT_NOT_REMITTED_FOR_THE_MONTH>" & totalRecieved & "</AMOUNT_NOT_REMITTED_FOR_THE_MONTH>")
                    oWrite.WriteLine("</ITEMS_DATA>")
                End If


            Loop
            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")

            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub
    Private Sub QAR2000()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Enpower_midas;User ID=ibs;Pwd = vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalPart As Double = 0

        cmdUser = conn.CreateCommand
        Try
            ' sql = "with tab as (select txtidno,fkimemberid, pkiclientid,quartstatementgenerated, txtclientname from tblclients, tblmemberfundinformation b, tblemailstatusfemi2, tblpeople d where(pkimemberid = fkimemberid And d.pkipersonid = b.fkipersonid And pkiclientid = fkiclientid)and isretiree = 0 )select distinct pkiclientid, txtclientname, count(distinct txtidno) as totalPart,b.employer_code as employer_code ,b.employer_name as employer_name, (select count(distinct txtidno) from tab where pkiclientid = a.pkiclientid and quartstatementgenerated =1) as totalSent from tab a ,mfr500 b where pkiclientid = fkiclientid and b.employer_name not like '%&%' group by pkiclientid, txtclientname,b.employer_code,b.employer_name order by txtclientname"




            sql = "with tab as (select txtidno,fkimemberid, pkiclientid,quartstatementgenerated,txtclientname from Enpower_midas.dbo.tblclients, enpower_midas.dbo.tblmemberfundinformation b, enpower_midas.dbo.tblemailstatus,enpower_midas.dbo.tblpeople d where(pkimemberid = fkimemberid And d.pkipersonid = b.fkipersonid and pkiclientid = fkiclientid)and isretiree = 0 )select distinct a.pkiclientid, b.txtaltclientname, count(distinct txtidno) as totalPart,c.employer_code as employer_code ,c.employer_name as employer_name, (select count(distinct txtidno) from tab where pkiclientid = a.pkiclientid and quartstatementgenerated =1) as totalSent from tab a ,Enpower_midas.dbo.tblclients b, pencom_employer_codes_back c where a.pkiclientid = b.pkiclientid and b.pkiclientid = c.mclientid and c.employer_code is not null and c.employer_code not in  ('PR0000064296','PR0000058532','PR0000154477','PR0000246399','PR0000087352','PR0000001959','PR0000648453','PR0002001852','PR0000013067','LWFIRM000221','PR0000006394','PR0000001053','PR0000000935','PR0000092481','PR0000161070','PR0000050005','UNIONS000653','PR0000298055','PU000020D008','PR0002005374','PR0000045449','PR0000124136','PR0000008095','PR0000635344','PRSCH0000730','PU000032B007','PU000036F002','PR0000324899','PU000045A001','PU000044A001','PU000042A001','PU0000220001','PU000038A001','PU000052A002','PR0000631951','PR0000108076','PR0000000558','PRSCH0001996','PR0000110042','PR0000063377','PR0000613413','PRHOSP000327','PU000035B003','PR0000024211','PR0000196748','PU000032B007','PU0000600001','PR0000499348','PR0000203646','PR0000621717','PR0000600664','PR0000198901','PR0000636512','PR0000076075','PU0000230001','PR0000610329','PR0000639130','PRSCH0000303','PR0000020088','PR0000012108','PR0000003923','LWFIRM000128','PR0000088772','PR0000054523','PR0000050129','PR0000032706','PR0000017781','PR0000008831','PR0000038815','PR0000025817','PU000035B003','PU000036F002','PU000044A001','PU000045A001','PU0000600001','PU000020E005','PU0000230001','PR0000724744','PR0000023079','PR0000038328','PR0000023336','LWFIRM000556','PRSCH0001176','LWFIRM000040','PR0000024210','PR0000051954','PR0000627541','PRSCH0002554','PU000044B012','PR0000288974','PR0000020439','PR0002002768','PR0000343148','PU000020F013','PRHOSP000297','UNIONS001280','PR0000193497','PR0000012356','PR0000615022','PRSCH0002702','PR0000056527','PU000043A004','PR0000066366','PRSCH0001784','PR0000023264','PR0002000984','PU000036F004','LWFIRM000132','UNIONS001629','PR0000637579','PR0000034866','PR0000013455','PR0000642134','LWFIRM000041','PR0000017075','PRSCH0001543','PR0000025817','LWFIRM000040','PRSCH0001909','LWFIRM000156','PRSCH0001177','PRSCH0001724','PR0002008607','PR0000007415','PR0000000041','PR0000064280','PU000025B009','PR0000199327','PR0000003159',' PR000438666','PR0000691554','PR0000001654','PR0000609526','PR0000261272','PR000438666','PR0000067318','PRHOSP000461','PR0000430453','PRSCH0001980','PRHOSP000309','PR0000106734','PR0000012497','PRSCH0005119','PR0000638887','PU000035B002','PR0002003919','PR0000017148','PRSCH0002416','PR0000065744','PR0000062769','PR0000078320','PR0000665438','PR0000045623','PR0002002026','PR0000031909','PRTEMP001735','PR0000022435','STZAMIN00005','PU000035B009','STOGSCH00525','STOGSCH00524','PR0000015930','PR0000058192','STOGSCH00523','PR0000154103','PR0000053193','PR0000379701','STKDSCH00016','STKDSCH00064','STOGSCH00527','PR0000375558','PR0000269837','PR0000418197','PU000052B002','PR0000021950','PR0000002753','PR0000015780','PR0000242552','PR0000040590','STOGSCH00526','STOGSCH00522','STOGSCH00525','STOGSCH00524','PR0000015930','PR0000058192','STOGSCH00523','PR0000154103','PR0000053193','PR0000379701','STKDSCH00016','STKDSCH00064','STOGSCH00527','PR0000375558','PR0000269837','PR0000418197','PU000052B002','PR0000021950','STLALGA00003','STOSSCH00652','PR0000019730','PR0000318923','PR0000145084','PR0000470961','PR0000019454','PR0000073396','PR0000021486','PR0000117656','UNIONS000159','PR0000064021','PR0000021570','PR0000071487','PR0000003315','PR0000219533','STKDSCH00119','STKDPAR00023','PR0000015620','PR0000472862','PR0000068802','PR0000030522','PR0000222373','PR0000008206','PR0000009632','PRSCH0000731','PR0000049490','PR0000002143','STOGSCH00616','STKDSCH00001','PR0000007139','PR0000001161','STOGSCH00717','PR0000011666','PR0000046188','PR0000041096','PR0000455536','PR0000667768','PR0000029060','UNIONS000034','PR0000092709','STOGSCH00016','PR0000006565','PR0000134615','PR0000439916','PR0000009072','PU000032B012','PU000036B009','PU000036B004','PU000032D026','PU000036B011','PU000036B007','PU000036B010' ,'PU000036B001' ,'PU000036B005' ,'PU000041C008' ,'PRSCH0000352' ,'PU000036D006','PU000036D008' ,'PU000036D007' ,'PU000036B006' ,'PU000036F035' ,'PU000025B015' ,'PU000025B003' ,'PU000036E003' ,'PU000036E001' ,'PU000036E002' ,'PU000025B004' ,'PU000025B013' ,'PU000036C024' ,'PU000025B001' ,'PU000025B006' ,'PU000036B002' ,'PU000036B008' ,'PU000032D031' ,'PR0002000136' ,'PU000025C009' ,'PU000036G007' ,'PU000036D003' ,'PU000032E013' ,'PU000032E006' ,'PU000032E014' ,'PU000032E015' ,'PU000032E010' ,'PU000032E016' ,'PU000032E004' ,'PU000032E003' ,'PU000032E002' ,'PU000036D002' ,'PU000036C016' ,'PU000036C023' ,'PU000036C010' ,'PU000036C004' ,'PU000036C014' ,'PU000036C003' ,'PU000036C005' ,'PU000036C017' ,'PU000036C013' ,'PU000036C012' ,'PRSCH0000091' ,'PU000025C001' ,'PU000025C003' ,'PU000025B014' ,'PR0000004119' ,'PU000036B003','PU000025B007' ,'PU000025B002','PU000025C005','PR000043741','PU000036C019' ,'PR0000437419','PU000041C010','PU000038B001','PR0000199528','PU000025B012','PR0000659929','PRSCH0000785','PU000032E007'    ) group by a.pkiclientid, b.txtaltclientname,c.employer_code,c.employer_name having count(distinct txtidno) > 0 and (select count(distinct txtidno) from tab where pkiclientid = a.pkiclientid and quartstatementgenerated =1) > 0 order by b.txtaltclientname "




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tab")
            dtUser = dsUser.Tables("tab")

            Do While i < dtUser.Rows.Count

                Reporttotal = Reporttotal + dtUser.Rows(i).Item("totalSent")
                totalPart = totalPart + dtUser.Rows(i).Item("totalPart")
                i = i + 1

            Loop
            i = 0

            'conn.Close()
            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\QAR2000.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_043.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>QAR2000</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>Returns on Quarterly RSA Statement Sent to Contributors</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>023</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>Leadway Pensure PFA Limited</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")

            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")



            Do While i < dtUser.Rows.Count
                Dim empName As String
                empName = dtUser.Rows(i).Item("employer_name")
                empName = empName.Replace("&", "&amp;")
                oWrite.WriteLine("<ITEMS_DATA>")
                oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                oWrite.WriteLine("<EMPLOYER_CODE>" & dtUser.Rows(i).Item("employer_code") & "</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")
                oWrite.WriteLine("<NO_OF_RSAS>" & dtUser.Rows(i).Item("totalPart") & "</NO_OF_RSAS>")
                oWrite.WriteLine("<NO_OF_STATEMENTS>" & dtUser.Rows(i).Item("totalSent") & "</NO_OF_STATEMENTS>")
                oWrite.WriteLine("<MEANS_OF_DISPATCH>DISPATCH RIDER</MEANS_OF_DISPATCH>")
                oWrite.WriteLine("<REMARKS>OK</REMARKS>")
                oWrite.WriteLine("</ITEMS_DATA>")
                sn = sn + 1
                i = i + 1




                If i = dtUser.Rows.Count Then

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<NO_OF_RSAS>" & totalPart & "</NO_OF_RSAS>")
                    oWrite.WriteLine("<NO_OF_STATEMENTS>" & Reporttotal & "</NO_OF_STATEMENTS>")
                    oWrite.WriteLine("<MEANS_OF_DISPATCH>TOTAL</MEANS_OF_DISPATCH>")
                    oWrite.WriteLine("<REMARKS>TOTAL</REMARKS>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                    oWrite.WriteLine("</REPORT_DATA>")
                    oWrite.WriteLine("<REPORT_FOOTER>")
                    oWrite.WriteLine("<CONTACT_DETAILS>")
                    oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
                    oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
                    oWrite.WriteLine("<EXTN>8504</EXTN>")
                    oWrite.WriteLine("</CONTACT_DETAILS>")
                    oWrite.WriteLine("</REPORT_FOOTER>")
                    oWrite.WriteLine("</PENCOM_REPORT>")
                End If






            Loop

            'oWrite.WriteLine("</REPORT_DATA>")
            'oWrite.WriteLine("<REPORT_FOOTER>")
            'oWrite.WriteLine("<CONTACT_DETAILS>")
            'oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            'oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            'oWrite.WriteLine("<EXTN>8504</EXTN>")
            'oWrite.WriteLine("</CONTACT_DETAILS>")
            'oWrite.WriteLine("</REPORT_FOOTER>")
            'oWrite.WriteLine("</PENCOM_REPORT>")
            oWrite.Close()
            conn.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub
    Private Sub QAR1300()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Moneytor_inv;User ID=ibs;Pwd=sa"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalPart As Double = 0
        cmdUser = conn.CreateCommand
        Try
            sql = "select  * from ProffServices "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ProffServices")
            dtUser = dsUser.Tables("ProffServices")
            conn.Close()
            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\QAR1300.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""SAR_SCHEMA_004.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>QAR1300</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>RETURN ON PROFESSIONAL SERVICE PROVIDERS TEMPLATE</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>023</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>Leadway Pensure PFA Limited</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")

            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                oWrite.WriteLine("<ITEM_DATA>")
                oWrite.WriteLine("<DESCRIPTION>" & dtUser.Rows(i).Item("Servicetype") & "</DESCRIPTION>")
                oWrite.WriteLine("<FULLNAME>" & dtUser.Rows(i).Item("FullName") & "</FULLNAME>")
                oWrite.WriteLine("<POSTAL_ADDRESS>" & dtUser.Rows(i).Item("PostAddy") & "</POSTAL_ADDRESS>")
                oWrite.WriteLine("<PHYSICAL_ADDRESS>" & dtUser.Rows(i).Item("PhyAddy") & "</PHYSICAL_ADDRESS>")
                oWrite.WriteLine("<TELEPHONE_NUMBER>" & dtUser.Rows(i).Item("Telephone") & "</TELEPHONE_NUMBER>")
                oWrite.WriteLine("<E_MAIL_ADDRESS>" & dtUser.Rows(i).Item("EmailAddy") & "</E_MAIL_ADDRESS>")
                oWrite.WriteLine("<DATE_OF_APPOINTMENT>" & Format(dtUser.Rows(i).Item("D_ate"), "yyy-MM-dd") & "</DATE_OF_APPOINTMENT>")
                oWrite.WriteLine("<DATE_OF_RESIGNATION>" & Format(dtUser.Rows(i).Item("D_ate"), "yyy-MM-dd") & "</DATE_OF_RESIGNATION>")

                'Format(d_ate, "yyy-MM-dd")
                oWrite.WriteLine("</ITEM_DATA>")
                i = i + 1
            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")
            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")
            oWrite.Close()
            conn.Close()
            QAR2000()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub
    Private Sub QAR1200()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Moneytor_inv;User ID=ibs;Pwd=sa"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalPart As Double = 0
        cmdUser = conn.CreateCommand
        Try
            sql = "select  * from BranchReturn "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "BranchReturn")
            dtUser = dsUser.Tables("BranchReturn")
            conn.Close()
            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\QAR1200.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""SAR_SCHEMA_003.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>QAR1200</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>RETURN ON BRANCH NETWORK</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE_PFC_CODE>023</PFA_CODE_PFC_CODE>")
            oWrite.WriteLine("<PFA_NAME_PFC_NAME>Leadway Pensure PFA Limited</PFA_NAME_PFC_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")

            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                oWrite.WriteLine("<ITEM_DATA>")
                oWrite.WriteLine("<BRANCH_CODE>" & dtUser.Rows(i).Item("BranchCode") & "</BRANCH_CODE>")
                oWrite.WriteLine("<BRANCH_NAME>" & dtUser.Rows(i).Item("BranchName") & "</BRANCH_NAME>")
                oWrite.WriteLine("<ADDRESS>" & dtUser.Rows(i).Item("BranchAddress") & "</ADDRESS>")
                oWrite.WriteLine("<CITY>" & dtUser.Rows(i).Item("City") & "</CITY>")
                oWrite.WriteLine("<STATE_CODE>" & dtUser.Rows(i).Item("State") & "</STATE_CODE>")
                oWrite.WriteLine("<TELEPHONE_NUMBER>" & dtUser.Rows(i).Item("Telephone") & "</TELEPHONE_NUMBER>")
                oWrite.WriteLine("<FAX_NUMBER>" & dtUser.Rows(i).Item("Fax") & "</FAX_NUMBER>")
                oWrite.WriteLine("<LOCAL_GOVERNMENT>" & dtUser.Rows(i).Item("LGA") & "</LOCAL_GOVERNMENT>")
                oWrite.WriteLine("<DATE_OPENED>" & Format(dtUser.Rows(i).Item("D_ate"), "yyy-MM-dd") & "</DATE_OPENED>")
                oWrite.WriteLine("<TOTAL_NUMBER_OF_CONTRIBUTORS>" & dtUser.Rows(i).Item("Contributors") & "</TOTAL_NUMBER_OF_CONTRIBUTORS>")
                oWrite.WriteLine("<TOTAL_CONTRIBUTION>" & dtUser.Rows(i).Item("Contribution") & "</TOTAL_CONTRIBUTION>")
                oWrite.WriteLine("<TOTAL_ASSET>" & Format(dtUser.Rows(i).Item("Asset"), "0##.00") & "</TOTAL_ASSET>")
                oWrite.WriteLine("<TOTAL_SENIOR>" & dtUser.Rows(i).Item("SeniorStaff") & "</TOTAL_SENIOR>")
                oWrite.WriteLine("<TOTAL_JUNIOR>" & dtUser.Rows(i).Item("JuniorStaff") & "</TOTAL_JUNIOR>")
                'Format(d_ate, "yyy-MM-dd")
                oWrite.WriteLine("</ITEM_DATA>")
                i = i + 1
            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")
            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")
            oWrite.Close()
            conn.Close()
            QAR1300()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub
    Private Sub QAR1100()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Moneytor_inv;User ID=ibs;Pwd=sa"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalPart As Double = 0
        cmdUser = conn.CreateCommand
        Try
            sql = "select  * from CompanyProfile "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "CompanyProfile")
            dtUser = dsUser.Tables("CompanyProfile")
            conn.Close()
            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            oWrite = File.CreateText("C:\QAR1100.xml")
            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""SAR_SCHEMA_002.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>QAR1100</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>RETURN ON CORPORATE PROFILE</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE_PFC_CODE>023</PFA_CODE_PFC_CODE>")
            oWrite.WriteLine("<PFA_NAME_PFC_NAME>Leadway Pensure PFA Limited</PFA_NAME_PFC_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")

            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                oWrite.WriteLine("<ITEM_DATA>")
                oWrite.WriteLine("<ADDRESS>" & dtUser.Rows(i).Item("Address_1") & "</ADDRESS>")
                oWrite.WriteLine("<CITY>" & dtUser.Rows(i).Item("City_1") & "</CITY>")
                oWrite.WriteLine("<STATE_CODE>" & dtUser.Rows(i).Item("State_Code") & "</STATE_CODE>")
                oWrite.WriteLine("<E_MAIL>" & dtUser.Rows(i).Item("E_mailAddy") & "</E_MAIL>")
                oWrite.WriteLine("<TELPHONE_1>" & dtUser.Rows(i).Item("PFA_Tel_1") & "</TELPHONE_1>")
                oWrite.WriteLine("<TELPHONE_2>" & dtUser.Rows(i).Item("PFA_Tel_2") & "</TELPHONE_2>")
                oWrite.WriteLine("<FAX_1>" & dtUser.Rows(i).Item("PFA_Fax_1") & "</FAX_1>")
                oWrite.WriteLine("<FAX_2>" & dtUser.Rows(i).Item("PFA_Fax_2") & "</FAX_2>")
                oWrite.WriteLine("<LICENSE_NO>" & dtUser.Rows(i).Item("Lic_no") & "</LICENSE_NO>")
                oWrite.WriteLine("<NO_OF_SHAREHOLDERS>" & dtUser.Rows(i).Item("Shareholder") & "</NO_OF_SHAREHOLDERS>")
                oWrite.WriteLine("<NO_OF_DIRECTORS>" & dtUser.Rows(i).Item("Directors") & "</NO_OF_DIRECTORS>")
                oWrite.WriteLine("<NO_OF_BRANCHES_APPROVED>" & dtUser.Rows(i).Item("Branches_Approved") & "</NO_OF_BRANCHES_APPROVED>")
                oWrite.WriteLine("<NUMBER_OF_BRANCHES>" & dtUser.Rows(i).Item("Total_Branches") & "</NUMBER_OF_BRANCHES>")
                oWrite.WriteLine("<TOTAL_ORDINARY_SHARES_ISSUED>" & dtUser.Rows(i).Item("Total_Ord_Share") & "</TOTAL_ORDINARY_SHARES_ISSUED>")
                oWrite.WriteLine("<NUMBER_OF_BRANCHES_NOT_APPROVED>" & dtUser.Rows(i).Item("Branches_not_Approved") & "</NUMBER_OF_BRANCHES_NOT_APPROVED>")
                oWrite.WriteLine("<PRIVATE_INDIVIDUAL>" & dtUser.Rows(i).Item("Private_INV") & "</PRIVATE_INDIVIDUAL>")
                oWrite.WriteLine("<FOREIGN_INVESTMENT>" & dtUser.Rows(i).Item("Foreign_INV") & "</FOREIGN_INVESTMENT>")
                oWrite.WriteLine("<INSTITUTION_INVESTMENT>" & dtUser.Rows(i).Item("Inst_INV") & "</INSTITUTION_INVESTMENT>")
                'Format(d_ate, "yyy-MM-dd")
                oWrite.WriteLine("<COM_DATE>" & Format(dtUser.Rows(i).Item("COM_Date"), "yyy-MM-dd") & "</COM_DATE>")
                oWrite.WriteLine("<YEAR_END>" & dtUser.Rows(i).Item("Year_End") & "</YEAR_END>")
                oWrite.WriteLine("<NO_OF_AUDITORS>" & dtUser.Rows(i).Item("No_of_auditors") & "</NO_OF_AUDITORS>")
                oWrite.WriteLine("<AUDITOR>")
                oWrite.WriteLine("<FIRM>" & dtUser.Rows(i).Item("Audit_Firm_1") & "</FIRM>")
                oWrite.WriteLine("<ADDRESS>" & dtUser.Rows(i).Item("Audit_Address_1") & "</ADDRESS>")
                oWrite.WriteLine("<CITY>" & dtUser.Rows(i).Item("Audit_City_1") & "</CITY>")
                oWrite.WriteLine("<STATE_CODE>" & dtUser.Rows(i).Item("Audit_State_Code_1") & "</STATE_CODE>")
                oWrite.WriteLine("<PHONE_NUMBER>" & dtUser.Rows(i).Item("Audit_Phone_1") & "</PHONE_NUMBER>")
                oWrite.WriteLine("<FAX_NUMBER>" & dtUser.Rows(i).Item("Audit_Fax_1") & "</FAX_NUMBER>")
                oWrite.WriteLine("</AUDITOR>")

                oWrite.WriteLine("</ITEM_DATA>")

                i = i + 1
            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")
            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")
            oWrite.Close()
            conn.Close()
            QAR1200()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub MFR600()

        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalPart As Double = 0
        Dim ClientAddy As String
        cmdUser = conn.CreateCommand
        Try

            sql = "with tab as (select  datediff(day,a.valuedate,getdate()) as Overtime,a.Oustanding as Oustanding,a.employer_code as employer_code,b.employer_code as txtsarsno,b.employer_name as employer_name from contributioncontrol a,pencom_employer_codes b, tblclients c where recstatus ='c' and Oustanding > 5 and valuedate > '2009-05-01' and a.employer_code is not null and a.employer_code > 0 and a.employer_code = c.pkiclientid and c.txtaltclientname = b.employer_name and c.txtaltclientname in (Select employer_name from pencom_employer_codes where  employer_name is not null and employer_code not in ('PR0000261272','PR0000007139','PR0000002143','PR0000003315','PR0000015780','PR0000015930','PR0000019730','PR0000379701','PR0000154477','PR0000242552','PR0000219533','STKDSCH00023','PR0000246399','PR0000001053','PR0000001161','PR0000067318','PR0000040590','PR0000058532','PR0000031909','PU000052B002','STKDSCH00022','STKDSCH00032','PR0000455536','PR0000269837','PR0000117656','PR0000000935','NGCS00000705','PR0000375558','PR0000049490','PR0000418197','PRBNK0000014','PRBNK0000014','PRBNK0000084','PR0000439916','PR0000002753','PU000044B046','PU000032B012','PR0000030522','PR0000023966','PR0000977115','PR0000009072','PR0000977115','PR0000009632','PR0002005374','PR0002005374','PR0000268808','PR0000318923','PU000041C007','PRSCH0000091','PR0000056411' ,'PR0000002736','PR0000058192','PU000036D007','PU000036B002' ,'PU000036D006' ,'PU000038B001' ,'PU000036B005' ,'PU000036B010','PU000036B001','PU000036B015','PU000025C001' ,'PU000025C003' ,'PU000036B003'  )))select * from tab where txtsarsno not in ('PR0000977115','PU000036B007','PU000025B015','PU000025B012' ,'PU000036C004','STLAPAR00053','PR0000022230','PU000036B006','PU000025B001','PRSCH0000352','PU000025B013','PR0000006297' ,'PU000036F031','PU000025B003','PRSCH0000785','PU000025B002','PU000025B007','PU000036E003')"




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            conn.Close()
            Do While j < dtUser.Rows.Count
                Reporttotal = Reporttotal + CDbl(dtUser.Rows(j).Item("Oustanding"))
                j = j + 1
            Loop


            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            Dim to_30 As Double = 0, to31_60 As Double = 0, to61_90 As Double = 0, to90_above As Double = 0
            'Dim o_30 As Double = 0, o31_60 As Double = 0, o61_90 As Double = 0, o90_above As Double = 0
            oWrite = File.CreateText("C:\MFR600.xml")


            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_044.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>MFR600</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>Returns on Age Analysis of Contributions Received But Not Credited</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>023</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>Leadway Pensure PFA Limited</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                clientInfo.Clear()
                Dim o_30 As Double = 0, o31_60 As Double = 0, o61_90 As Double = 0, o90_above As Double = 0

                Dim empName As String = ""
                'clientInfo = getClientInfo(dtUser.Rows(i).Item("employer_code"))
                ' clientInfo = getClientInfo(dtUser.Rows(i).Item("employer_code"))
                If dtUser.Rows(i).Item("Overtime") <= 30 Then
                    to_30 = to_30 + dtUser.Rows(i).Item("Oustanding")
                    o_30 = dtUser.Rows(i).Item("Oustanding")

                ElseIf dtUser.Rows(i).Item("Overtime") > 30 And dtUser.Rows(i).Item("Overtime") <= 60 Then
                    to31_60 = to31_60 + dtUser.Rows(i).Item("Oustanding")
                    o31_60 = dtUser.Rows(i).Item("Oustanding")

                ElseIf dtUser.Rows(i).Item("Overtime") > 60 And dtUser.Rows(i).Item("Overtime") <= 90 Then
                    to61_90 = to61_90 + dtUser.Rows(i).Item("Oustanding")
                    o61_90 = dtUser.Rows(i).Item("Oustanding")

                ElseIf dtUser.Rows(i).Item("Overtime") > 90 Then
                    to90_above = to90_above + dtUser.Rows(i).Item("Oustanding")
                    o90_above = dtUser.Rows(i).Item("Oustanding")
                End If

                'empName = clientInfo.Item(0)
                empName = dtUser.Rows(i).Item("employer_name")
                empName = empName.Replace("&", "&amp;")

                oWrite.WriteLine("<ITEMS_DATA>")
                oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                'oWrite.WriteLine("<EMPLOYER_CODE>" & clientInfo.Item(2) & "</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_CODE>" & dtUser.Rows(i).Item("txtsarsno") & "</EMPLOYER_CODE>")
                oWrite.WriteLine("<EMPLOYER_NAME>" & empName & "</EMPLOYER_NAME>")


                oWrite.WriteLine("<AGE_ANALYSIS>")

                oWrite.WriteLine("<DAYS0-30>" & Format(o_30, "0##.00") & "</DAYS0-30>")
                oWrite.WriteLine("<DAYS31-60>" & Format(o31_60, "0##.00") & "</DAYS31-60>")
                oWrite.WriteLine("<DAYS61-90>" & Format(o61_90, "0##.00") & "</DAYS61-90>")
                oWrite.WriteLine("<ABOVE90-DAYS>" & Format(o90_above, "0##.00") & "</ABOVE90-DAYS>")

                oWrite.WriteLine("</AGE_ANALYSIS>")

                oWrite.WriteLine("<REASONS_FOR_NOT_CREDITING>OK</REASONS_FOR_NOT_CREDITING>")
                oWrite.WriteLine("</ITEMS_DATA>")



                i = i + 1
                sn = sn + 1
                If i = dtUser.Rows.Count Then
                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<EMPLOYER_CODE>TOTAL</EMPLOYER_CODE>")
                    oWrite.WriteLine("<EMPLOYER_NAME>TOTAL</EMPLOYER_NAME>")
                    oWrite.WriteLine("<AGE_ANALYSIS>")

                    oWrite.WriteLine("<DAYS0-30>" & Format(to_30, "0##.00") & "</DAYS0-30>")
                    oWrite.WriteLine("<DAYS31-60>" & Format(to31_60, "0##.00") & "</DAYS31-60>")
                    oWrite.WriteLine("<DAYS61-90>" & Format(to61_90, "0##.00") & "</DAYS61-90>")
                    oWrite.WriteLine("<ABOVE90-DAYS>" & Format(to90_above, "0##.00") & "</ABOVE90-DAYS>")

                    oWrite.WriteLine("</AGE_ANALYSIS>")
                    oWrite.WriteLine("<REASONS_FOR_NOT_CREDITING>TOTAL</REASONS_FOR_NOT_CREDITING>")
                    oWrite.WriteLine("</ITEMS_DATA>")
                End If


            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")

            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            ' conn.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub MFR208()
        Dim sqll As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Moneytor_INV;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dttUser As New DataTable
        Dim i As Integer = 0, j As Integer
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalMV As Double = 0, totalCost As Double = 0
        Dim ClientAddy As String

        Try




            'Dim d_atee As Date = CDate("2011/12/30")
            Dim d_atee As Date = CDate(Me.txtdate.Text)

            sqll = "select b.symbol,qty,CostOfAsset,c.ClosePrice, (c.ClosePrice * qty) as MarketValue, -((c.ClosePrice * qty) - CostOfAsset) as GainLoss   from valuationhistory,EqMaster b,eqprices c where id2link = b.shareid and id2link = c.shareid and c.qoutedDate = '" & d_atee & "' and  valuationdate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and id_investmenTtype = 'EQ' AND qty > 0 and ((c.ClosePrice * qty) - CostOfAsset) < 0"

            '    sql = "select b.symbol,qty,CostOfAsset,c.ClosePrice, (c.ClosePrice * qty) as MarketValue, -((c.ClosePrice * qty) - CostOfAsset) as GainLoss   from valuationhistory,EqMaster b,eqprices c where id2link = b.shareid and id2link = c.shareid and c.qoutedDate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and  valuationdate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and id_investmenTtype = 'EQ' AND qty > 0 and ((c.ClosePrice * qty) - CostOfAsset) < 0"

            'and -((c.ClosePrice * qty) - CostOfAsset)>0"



            'Format(CDate(txtdate.Text), "yyy-MM-dd")
            'month(ValueDate) = '" & Month(txtdate.Text) & "' and year(ValueDate) = '" & Year(txtdate.Text) & "'
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = sqll
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "valuation")
            dttUser = dsUser.Tables("valuation")
            conn.Close()

            '  MsgBox("" & sqll)

            Do While j < dttUser.Rows.Count
                Reporttotal = Reporttotal + CDbl(dttUser.Rows(j).Item("GainLoss"))
                totalMV = totalMV + CDbl(dttUser.Rows(j).Item("MarketValue"))
                totalCost = totalCost + CDbl(dttUser.Rows(j).Item("CostOfAsset"))
                j = j + 1
            Loop



            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            Dim to_30 As Double = 0, to31_60 As Double = 0, to61_90 As Double = 0, to90_above As Double = 0

            oWrite = File.CreateText("C:\MFR208.xml")


            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_036.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>MFR208</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>BREAKDOWN OF CODE 223100 - SCHEDULE OF UNREALISED LOSSES</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>023</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>Leadway Pensure PFA Limited</PFA_NAME>")
            oWrite.WriteLine("<SCHEME_CODE>023</SCHEME_CODE>")
            oWrite.WriteLine("<SCHEME_NAME>Retirement Saving Account Scheme</SCHEME_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dttUser.Rows.Count
                clientInfo.Clear()

                oWrite.WriteLine("<ITEMS_DATA>")

                oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                oWrite.WriteLine("<ITEM_DESCRIPTION>" & dttUser.Rows(i).Item("symbol") & "</ITEM_DESCRIPTION>")
                oWrite.WriteLine("<COST_CARRYING_VALUE>" & Format(dttUser.Rows(i).Item("CostOfAsset"), "0##.00") & "</COST_CARRYING_VALUE>")
                oWrite.WriteLine("<MARKET_VALUE>" & Format(dttUser.Rows(i).Item("MarketValue"), "0##.00" & "</MARKET_VALUE>"))
                oWrite.WriteLine("<LOSS>" & Format(dttUser.Rows(i).Item("GainLoss"), "0##.00" & "</LOSS>"))

                oWrite.WriteLine("</ITEMS_DATA>")



                i = i + 1
                sn = sn + 1
                If i = dttUser.Rows.Count Then

                    oWrite.WriteLine("<ITEMS_DATA>")

                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<ITEM_DESCRIPTION>TOTAL</ITEM_DESCRIPTION>")
                    oWrite.WriteLine("<COST_CARRYING_VALUE>" & totalCost & "</COST_CARRYING_VALUE>")
                    oWrite.WriteLine("<MARKET_VALUE>" & totalMV & "</MARKET_VALUE>")
                    oWrite.WriteLine("<LOSS>" & Reporttotal & "</LOSS>")

                    oWrite.WriteLine("</ITEMS_DATA>")

                End If


            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")
            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            ' conn.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub


    Private Sub MFR205()
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Moneytor_INV;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalMV As Double = 0, totalCost As Double = 0
        Dim ClientAddy As String
        cmdUser = conn.CreateCommand
        Try





            sql = "select sum(CostOfAsset) as totalCost,sum((c.ClosePrice * qty)) as MarketValue, sum(((c.ClosePrice * qty) - CostOfAsset)) as GainLoss   from valuationhistory,EqMaster b,eqprices c where id2link = b.shareid and id2link = c.shareid and c.qoutedDate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and valuationdate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and id_investmenTtype = 'EQ' AND qty > 0 and ((c.ClosePrice * qty) - totalCost)> 0"




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "valuationhistory")
            dtUser = dsUser.Tables("valuationhistory")
            conn.Close()

            Do While j < dtUser.Rows.Count
                Reporttotal = Reporttotal + CDbl(dtUser.Rows(j).Item("GainLoss"))
                totalMV = totalMV + CDbl(dtUser.Rows(j).Item("MarketValue"))
                totalCost = totalCost + CDbl(dtUser.Rows(j).Item("totalCost"))
                j = j + 1
            Loop


            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            Dim to_30 As Double = 0, to31_60 As Double = 0, to61_90 As Double = 0, to90_above As Double = 0

            oWrite = File.CreateText("C:\MFR205.xml")


            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFA_SCHEMA_033.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>MFR205</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>BREAKDOWN OF CODE 211610 - SCHEDULE OF UNREALISED GAINS</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>023</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>Leadway Pensure PFA Limited</PFA_NAME>")
            oWrite.WriteLine("<SCHEME_CODE>023</SCHEME_CODE>")
            oWrite.WriteLine("<SCHEME_NAME>Retirement Saving Account Scheme</SCHEME_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                clientInfo.Clear()

                oWrite.WriteLine("<ITEMS_DATA>")

                oWrite.WriteLine("<ITEM_CODE>411100</ITEM_CODE>")
                oWrite.WriteLine("<TYPE_OF_SECURITY>Ordinary shares</TYPE_OF_SECURITY>")
                oWrite.WriteLine("<COST_CARRYING_VALUE>" & dtUser.Rows(0).Item("totalCost") & "</COST_CARRYING_VALUE>")
                oWrite.WriteLine("<MARKET_VALUE>" & dtUser.Rows(0).Item("MarketValue") & "</MARKET_VALUE>")
                oWrite.WriteLine("<GAIN>" & dtUser.Rows(0).Item("GainLoss") & "</GAIN>")

                oWrite.WriteLine("</ITEMS_DATA>")


                oWrite.WriteLine("<ITEMS_DATA>")
                oWrite.WriteLine("<ITEM_CODE>411200</ITEM_CODE>")
                oWrite.WriteLine("<TYPE_OF_SECURITY>Equities of foreign companies</TYPE_OF_SECURITY>")
                oWrite.WriteLine("<COST_CARRYING_VALUE>0</COST_CARRYING_VALUE>")
                oWrite.WriteLine("<MARKET_VALUE>0</MARKET_VALUE>")
                oWrite.WriteLine("<GAIN>0</GAIN>")
                oWrite.WriteLine("</ITEMS_DATA>")

                oWrite.WriteLine("<ITEMS_DATA>")
                oWrite.WriteLine("<ITEM_CODE>411300</ITEM_CODE>")
                oWrite.WriteLine("<TYPE_OF_SECURITY>Close End Investment Fund</TYPE_OF_SECURITY>")
                oWrite.WriteLine("<COST_CARRYING_VALUE>0</COST_CARRYING_VALUE>")
                oWrite.WriteLine("<MARKET_VALUE>0</MARKET_VALUE>")
                oWrite.WriteLine("<GAIN>0</GAIN>")
                oWrite.WriteLine("</ITEMS_DATA>")


                oWrite.WriteLine("<ITEMS_DATA>")
                oWrite.WriteLine("<ITEM_CODE>411400</ITEM_CODE>")
                oWrite.WriteLine("<TYPE_OF_SECURITY>Open End Investment Fund</TYPE_OF_SECURITY>")
                oWrite.WriteLine("<COST_CARRYING_VALUE>0</COST_CARRYING_VALUE>")
                oWrite.WriteLine("<MARKET_VALUE>0</MARKET_VALUE>")
                oWrite.WriteLine("<GAIN>0</GAIN>")
                oWrite.WriteLine("</ITEMS_DATA>")


                oWrite.WriteLine("<ITEMS_DATA>")
                oWrite.WriteLine("<ITEM_CODE>411500</ITEM_CODE>")
                oWrite.WriteLine("<TYPE_OF_SECURITY>Hybrid Investment Fund</TYPE_OF_SECURITY>")
                oWrite.WriteLine("<COST_CARRYING_VALUE>0</COST_CARRYING_VALUE>")
                oWrite.WriteLine("<MARKET_VALUE>0</MARKET_VALUE>")
                oWrite.WriteLine("<GAIN>0</GAIN>")
                oWrite.WriteLine("</ITEMS_DATA>")


                i = i + 1
                sn = sn + 1
                If i = dtUser.Rows.Count Then

                    oWrite.WriteLine("<ITEMS_DATA>")
                    oWrite.WriteLine("<ITEM_CODE>411600</ITEM_CODE>")
                    oWrite.WriteLine("<TYPE_OF_SECURITY>TOTAL</TYPE_OF_SECURITY>")
                    oWrite.WriteLine("<COST_CARRYING_VALUE>" & totalCost & "</COST_CARRYING_VALUE>")
                    oWrite.WriteLine("<MARKET_VALUE>" & totalMV & "</MARKET_VALUE>")
                    oWrite.WriteLine("<GAIN>" & Reporttotal & "</GAIN>")
                    oWrite.WriteLine("</ITEMS_DATA>")

                End If


            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")
            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            ' conn.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub MFR116()

        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Moneytor_INV;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalRate As Integer
        Dim ClientAddy As String
        cmdUser = conn.CreateCommand
        Try


            sql = "select c.custcode,c.CompanyName,a.id_Inv,b.InterestRate as Rate,b.EffectiveDate,b.MaturityDate,a.CostOfAsset as Amount from valuationhistory a,dealmaster b,customer c where b.id_dealmaster = a.id2link and b.id_Customer = c.id_Customer and valuationdate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and id_investmenTtype in ('MD','MM') and id_Inv in ('FDB','FDD','TDD')"


            'Format(CDate(txtdate.Text), "yyy-MM-dd")
            'month(ValueDate) = '" & Month(txtdate.Text) & "' and year(ValueDate) = '" & Year(txtdate.Text) & "'

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "valuationhistory")
            dtUser = dsUser.Tables("valuationhistory")
            conn.Close()

            Do While j < dtUser.Rows.Count
                Reporttotal = Reporttotal + CDbl(dtUser.Rows(j).Item("Amount"))
                totalRate = totalRate + CDbl(dtUser.Rows(j).Item("Rate"))
                'totalCost = totalCost + CDbl(dtUser.Rows(j).Item("totalCost"))
                j = j + 1
            Loop



            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            Dim to_30 As Double = 0, to31_60 As Double = 0, to61_90 As Double = 0, to90_above As Double = 0

            oWrite = File.CreateText("C:\MFR116.xml")


            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFR_SCHEMA_014.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>" & "MFR116" & "</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>" & "BREAK DOWN OF CODE 113210- SCHEDULE OF TERM DEPOSITS WITH BANKS AND DISCOUNT HOUSES AS AT 30-SEP-11" & "</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                clientInfo.Clear()

                oWrite.WriteLine("<ITEMS_DATA>")

                oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")
                oWrite.WriteLine("<BANK_CODE>" & dtUser.Rows(i).Item("custcode") & "</BANK_CODE>")
                oWrite.WriteLine("<NAME_OF_BANK>" & dtUser.Rows(i).Item("CompanyName") & "</NAME_OF_BANK>")
                oWrite.WriteLine("<TYPE_OF_DEPOSIT>" & dtUser.Rows(i).Item("id_Inv") & "</TYPE_OF_DEPOSIT>")
                oWrite.WriteLine("<RATE>" & Format(dtUser.Rows(i).Item("Rate"), "###") & "</RATE>")
                oWrite.WriteLine("<VALUE_DATE>" & Format(CDate(dtUser.Rows(i).Item("EffectiveDate")), "yyy-MM-dd") & "</VALUE_DATE>")
                oWrite.WriteLine("<MATURITY_DATE>" & Format(CDate(dtUser.Rows(i).Item("MaturityDate")), "yyy-MM-dd") & "</MATURITY_DATE>")
                oWrite.WriteLine("<AMOUNT>" & Format(dtUser.Rows(i).Item("Amount"), "0##.00") & "</AMOUNT>")

                oWrite.WriteLine("</ITEMS_DATA>")



                i = i + 1
                sn = sn + 1
                If i = dtUser.Rows.Count Then
                    oWrite.WriteLine("<ITEMS_DATA>")

                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<BANK_CODE>TOTAL</BANK_CODE>")
                    oWrite.WriteLine("<NAME_OF_BANK>TOTAL</NAME_OF_BANK>")
                    oWrite.WriteLine("<TYPE_OF_DEPOSIT>TOTAL</TYPE_OF_DEPOSIT>")
                    oWrite.WriteLine("<RATE>" & totalRate & "</RATE>")
                    oWrite.WriteLine("<VALUE_DATE>" & Date.Now.Date & "</VALUE_DATE>")
                    oWrite.WriteLine("<MATURITY_DATE>" & Date.Now.Date & "</MATURITY_DATE>")
                    oWrite.WriteLine("<AMOUNT>" & Reporttotal & "</AMOUNT>")

                    oWrite.WriteLine("</ITEMS_DATA>")

                End If


            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")
            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            ' conn.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub MFR129()

        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600; Initial Catalog=Moneytor_INV;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0, j As Integer
        Dim sn As Integer = 1
        Dim Reporttotal As Double = 0, totalQty As Integer
        Dim ClientAddy As String
        cmdUser = conn.CreateCommand
        Try


            'sql = "select c.custcode,c.CompanyName,a.id_Inv,b.InterestRate as Rate,b.EffectiveDate,b.MaturityDate,a.CostOfAsset as Amount from valuationhistory a,dealmaster b,customer c where b.id_dealmaster = a.id2link and b.id_Customer = c.id_Customer and valuationdate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and id_investmenTtype in ('MD','MM') and id_Inv in ('FDB','FDD','TDD')"


            sql = "select b.stockExchangeID, b.Name,0 as StaticField,qty,CostOfAsset   from valuationhistory,EqMaster b,eqprices c where id2link = b.shareid and id2link = c.shareid and c.qoutedDate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and valuationdate = '" & Format(CDate(txtdate.Text), "yyy-MM-dd") & "' and id_investmenTtype = 'EQ' AND qty > 0"





            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "valuationhistory")
            dtUser = dsUser.Tables("valuationhistory")
            conn.Close()

            Do While j < dtUser.Rows.Count
                Reporttotal = Reporttotal + CDbl(dtUser.Rows(j).Item("CostOfAsset"))
                totalQty = totalQty + CDbl(dtUser.Rows(j).Item("qty"))
                'totalCost = totalCost + CDbl(dtUser.Rows(j).Item("totalCost"))
                j = j + 1
            Loop



            Dim d_ate As Date = Me.txtdate.Value
            Dim oWrite As System.IO.StreamWriter
            Dim to_30 As Double = 0, to31_60 As Double = 0, to61_90 As Double = 0, to90_above As Double = 0

            oWrite = File.CreateText("C:\MFR129.xml")


            oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
            oWrite.WriteLine("<!-- edited with Microsoft.Net System.IO Package. (http://microsoft.com) Schema designed by Leadway-Pensure PFA Limited-->")
            oWrite.WriteLine("<PENCOM_REPORT xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""PFR_SCHEMA_014.xsd"">")

            oWrite.WriteLine("<REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_CODE>" & "MFR129" & "</REPORT_CODE>")
            oWrite.WriteLine("<REPORT_NAME>" & "BREAK DOWN OF CODE 113510 SCHEDULE OF INVESTMENT IN ORDINARY SHARES AS AT 30-SEP-11" & "</REPORT_NAME>")
            oWrite.WriteLine("<PFA_CODE>" & "023" & "</PFA_CODE>")
            oWrite.WriteLine("<PFA_NAME>" & "Leadway Pensure PFA Limited" & "</PFA_NAME>")
            oWrite.WriteLine("<REPORT_DATE>" & Format(d_ate, "yyy-MM-dd") & "</REPORT_DATE>")
            oWrite.WriteLine("<TOTAL_AMOUNT>" & Format(Reporttotal, "0##.00") & "</TOTAL_AMOUNT>")
            oWrite.WriteLine("</REPORT_HEADER>")
            oWrite.WriteLine("<REPORT_DATA>")

            Do While i < dtUser.Rows.Count
                clientInfo.Clear()

                oWrite.WriteLine("<ITEMS_DATA>")

                oWrite.WriteLine("<SERIAL_NO>" & sn & "</SERIAL_NO>")

                oWrite.WriteLine("<NSE_CODE>" & dtUser.Rows(i).Item("stockExchangeID") & "</NSE_CODE>")
                oWrite.WriteLine("<NAME_OF_COMPANY>" & dtUser.Rows(i).Item("Name") & "</NAME_OF_COMPANY>")
                oWrite.WriteLine("<RATING_OF_INSTRUMENT>" & dtUser.Rows(i).Item("StaticField") & "</RATING_OF_INSTRUMENT>")
                oWrite.WriteLine("<NO_OF_SHARES>" & dtUser.Rows(i).Item("qty") & "</NO_OF_SHARES>")
                oWrite.WriteLine("<AMOUNT>" & dtUser.Rows(i).Item("CostOfAsset") & "</AMOUNT>")

                oWrite.WriteLine("</ITEMS_DATA>")



                i = i + 1
                sn = sn + 1
                If i = dtUser.Rows.Count Then
                    oWrite.WriteLine("<ITEMS_DATA>")

                    oWrite.WriteLine("<SERIAL_NO>TOTAL</SERIAL_NO>")
                    oWrite.WriteLine("<NSE_CODE>TOTAL</NSE_CODE>")
                    oWrite.WriteLine("<NAME_OF_COMPANY>TOTAL</NAME_OF_COMPANY>")
                    oWrite.WriteLine("<RATING_OF_INSTRUMENT>TOTAL</RATING_OF_INSTRUMENT>")
                    oWrite.WriteLine("<NO_OF_SHARES>" & totalQty & "</NO_OF_SHARES>")
                    oWrite.WriteLine("<AMOUNT>" & Reporttotal & "</AMOUNT>")


                    oWrite.WriteLine("</ITEMS_DATA>")

                End If


            Loop

            oWrite.WriteLine("</REPORT_DATA>")
            oWrite.WriteLine("<REPORT_FOOTER>")
            oWrite.WriteLine("<CONTACT_DETAILS>")
            oWrite.WriteLine("<NAME>FISAYO ESAN</NAME>")
            oWrite.WriteLine("<TEL_NO>01-2800850</TEL_NO>")
            oWrite.WriteLine("<EXTN>8504</EXTN>")
            oWrite.WriteLine("</CONTACT_DETAILS>")
            oWrite.WriteLine("</REPORT_FOOTER>")
            oWrite.WriteLine("</PENCOM_REPORT>")

            oWrite.Close()


            ' conn.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)
        End Try

    End Sub



 
    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

    End Sub

    Private Sub frmPencomXML_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class



Public Class States

    Dim sCode As String
    Dim sName As String
    Dim sID As Integer

    Property StateID() As Integer
        Get
            Return sID
        End Get
        Set(ByVal value As Integer)
            sID = value
        End Set
    End Property

    Property StateCode() As String
        Get
            Return sCode
        End Get
        Set(ByVal value As String)
            sCode = value
        End Set
    End Property

    Property StateName() As String
        Get
            Return sName
        End Get
        Set(ByVal value As String)
            sName = value
        End Set
    End Property

    Public Function PopulateStates() As List(Of States)

        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=Enpower40DB;Initial Catalog=EnpowerV4;User ID=ibs; Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()

        Dim state As New List(Of States), i As Integer = 0

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select ID,SYMBOL,NAME from State "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "States")
            dtUser = dsUser.Tables("States")

            Do While i < dtUser.Rows.Count

                    Dim _state As New States
                    _state.StateID = dtUser.Rows(i).Item("ID")
                    _state.StateCode = dtUser.Rows(i).Item("SYMBOL")
                    _state.StateName = dtUser.Rows(i).Item("NAME")
                    state.Add(_state)
                i = i + 1
           Loop

Return state

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        Finally
            conn.Close()
        End Try

        Return Nothing

    End Function

    Public Function getStateIDByCode(ByVal _stateCode As String) As String


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=Enpower40DB;Initial Catalog=EnpowerV4;User ID=ibs; Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

       
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select ID,SYMBOL,NAME from State where SYMBOL = '" & _stateCode & "' "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "States")
            dtUser = dsUser.Tables("States")
            Return dtUser.Rows(0).Item("ID")

            conn.Close()

        Catch ex As Exception

        End Try

    End Function


    Public Function getStateID(ByVal stateName As String) As String


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=Enpower40DB;Initial Catalog=EnpowerV4;User ID=ibs; Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select ID,SYMBOL,NAME from State where NAME = '" & stateName & "' "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "States")
            dtUser = dsUser.Tables("States")
            Return dtUser.Rows(0).Item("ID")

            conn.Close()

        Catch ex As Exception

        End Try






        'Try

        '    Dim mstate = PopulateStates()
        '    Dim querys = From m In mstate
        '                 Where(m.StateName = stateName)
        '                 Select Case m.StateID
        '    Return querys(0).ToString

        'Catch ex As Exception

        '    Return ""

        'End Try



    End Function

    'Public Function getStateCodebyCode(ByVal _stateCode As String) As String

    '    Try

    '        Dim mstate = PopulateStates()
    '        Dim querys = From m In mstate
    '                     Where(m.StateCode = _stateCode)
    '                     Select Case m.StateCode
    '        Return querys(0).ToString

    '    Catch ex As Exception

    '        Return ""

    '    End Try
    'End Function


    'Public Function getStateCode(ByVal stateName As String) As String

    '    Try

    '        Dim mstate = PopulateStates()
    '        Dim querys = From m In mstate
    '                     Where(m.StateName = stateName)
    '                     Select Case m.StateCode
    '        Return querys(0).ToString

    '    Catch ex As Exception

    '        Return ""

    '    End Try


    'End Function

    'Public Function getStateName(ByVal stateID As Integer) As String

    '    Dim mstate = PopulateStates()
    '    Dim querys = From m In mstate
    '                 Where(m.StateID = stateID)
    '                 Select Case m.StateName
    '    If (querys.Count > 0) Then
    '        Return querys(0).ToString
    '    Else
    '        Return Nothing
    '    End If

    'End Function

    'Public Function getStates() As List(Of String)

    '    Dim lstStates As New List(Of String)
    '    Dim mstate = PopulateStates()

    '    Dim query = From m In mstate
    '                Select Case m

    '    For Each a As States In query

    '        lstStates.Add(a.StateName)

    '    Next

    '    Return lstStates

    'End Function




End Class